# Refactoring notes

Larger changes that would make bugs easier to find. Each one comes from a problem hit while fixing things; see `TRACKER.md` for the fixes. Items 1 to 3 are done; the rest have not been started.

## Do first

### 1. Run tests in CI, starting with a prefab check (done)
Large value, medium effort.

- **Problem:** there are 110 test files in `Assets/Editor`, and CI runs none of them. A build only proves the code compiles.
- **What it cost:** all 25 star bullet prefabs were saved with `movingToCircle: 1`, so no star could hit. Nothing flagged it.
- **Still open:** the 110 older test scripts still do not run, and plants and animation events are not checked.
- **Change:** add a `game-ci/unity-test-runner` step (now `.github/workflows/checks.yml`). Add one test that instantiates every registered bullet, fires it at a zombie and asserts that health drops. Do the same later for plants and their animation events.

### 2. Keep runtime state out of prefabs (done)
Large value, medium effort.

- **Problem:** `Bullet` and its subclasses hold in-flight state (`movingToCircle`, `track`, `hasHitTarget`) in public fields, which Unity saves into prefabs. A value captured while the game was running becomes every new object's starting value.
- **Change:** make state private or `[NonSerialized]` and set it in one reset method (`InitData`). Keep only tuning values serialized.

### 3. Make a refused hit say why (done)
Medium value, small effort.

- **Problem:** `CheckZombie` and `BulletHitFilter.CanHit*` just return when a hit is refused. A wrong lane, a wrong flag and an airborne target all look the same on screen.
- **Change:** have one function decide hits and return a reason (`Orbiting`, `OtherLane`, `Airborne`, and so on). Log it in development builds.

## Larger restructuring

### 4. One way to spawn a projectile (done)
- **Done:** `CreateBullet.SetBullet` is the only factory. `Port41BulletHelper.SpawnBullet` and its directional and lobbed variants go through it, and the unused second factory (`BulletHelper`) is deleted. A missing registration now logs an error instead of silently firing a pea.

### 5. Replace the movement integer (steps 1 and 2 done)
- **Done:** `theMovingWay`, `SetBullet` and `SpawnBullet` take `BulletMoveWay`, so a bullet type can no longer be passed as a movement. Making it so exposed three shots using numbers no movement has (20, 23, 203).
- **Also done:** the unused per-movement classes are deleted; only the lob arc (`MoveWay_throw`) had callers.
- **Problem:** movement also depends on mover components added at run time and on the `FreeAim` flag, and the hit rules depend on all three. Homing stars fired in a direction can be moved by two of them at once.
- **Change:** one movement object per bullet, which also states whether it may hit other lanes.

### 6. One registry for plants and bullets (names done)
- **Done:** `CreateBullet.BulletType` holds all 266 projectiles under the original game's names (checked against the decompiled enum), and code uses those names instead of numbers. Plant and zombie IDs use the existing `MixData.PlantType` and `ZombieType` lists the same way. ID lists in collections and range checks are still numbers.
- **Problem:** IDs are still registered in `ResourceCatalog`, in the JSON manifests and in `CreateBullet.AddUniqueComponent`, with priority rules between them.
- **Change:** one table (or ScriptableObject per entry).

### 7. Catch broken links between animations and code (done)
- **Done:** `AnimationEventTests` fails CI when a plant or zombie animation calls a method nothing has. The known unanswered events are listed there; the original has no code for them either.
- **Problem:** animations call methods by name, and a missing method does nothing visible. Some special attacks have events with no code behind them, and Star Nut had firing code nothing called.
- **Change:** a test that checks every animation event has a receiver (part of item 1), then delete the uncalled methods.

### 8. Organize by feature, not by porting batch
- **Problem:** code sits in folders such as `Port41_B3`, `Port41_W6` and `Port41_M11b_Helpers`, so one plant's code, its bullet and its helpers are far apart.
- **Change:** move to `Plants/`, `Bullets/`, `Zombies/` and so on. Do this last and on its own, because it touches nearly every file (`.meta` files must move with them).

## Performance

### 9. Frame drops with many projectiles
Reported on the iPhone 15 with Threepeater + Pumpkin and Starfruit + Ice-shroom. Look at this whenever refactoring or fixing code that touches bullets.

- **Fixed:** the Three-line Pumpkin fired a Doom Squash projectile on every damage event, its own included, so it never stopped. It now follows its Almanac text.
- **Fixed:** pea, snow pea, puff and star hit effects now come from `ParticleManager`'s pool.
- **Possible remaining causes (not measured):** bullets are still instantiated and destroyed one by one; other hit effects still use `CreateParticle`; `GameAPP.PlayResolvedSound` scans every live sound.
- **Profiled (31 s on the iPhone 15, after the Pumpkin fix):** the main thread was busy about 37% of the time; `SetBullet` was under 1% of that and rendering over half. Pooling bullets is not worth it on this evidence.
- **Next:** if frames still drop, measure frame rate and GPU time during the drop.
