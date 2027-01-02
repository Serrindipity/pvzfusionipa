# Issue tracker (iPhone 15, English 4.2 build)

"Fixed in code" means built and installed (93653795d, 2026-12-26) but not yet confirmed on the device.

| # | Issue | Status | Cause |
|---|-------|--------|-------|
| 1 | Challenge fusions (Chompzilla and others) never unlock | Fixed in code | `Lim()` required levels the challenge menu does not offer |
| 2 | Black bars; game does not fill the screen | Fixed in code | A 16:9 frame inside the safe area, with nothing drawn around it |
| 3a | Camera "Size" setting has no effect in a level | Fixed in code | `InitCamPos()` reset the camera to the default size at level start |
| 3b | "GUI Size" seems to do nothing | Step fixed; else needs details | From the 110% default it skipped 115%. Otherwise no fault found. It only scales the seed bar and tools in a level, so nothing changes in the menu |
| 4 | Almanac Gold, Iron and Tower filters show the wrong plants | Fixed in code | They searched translated names for Chinese characters |
| 4b | Other Almanac buttons | Needs details | Which buttons fail has not been identified |
| 5 | Starfruit stars fly in skewed directions (none straight left or down) | Fixed in code | Aim was measured from the plant's feet to each muzzle instead of read from the muzzle's rotation. Affected the starfruit family; Star Puff had its own wrong directions |
| 6 | Star Puff does no damage to zombies in other lanes | Fixed in code | It fired the Firekelp projectile, which only hits its own lane. It now fires small stars |
| 7 | Angled and vertical shots from other plants pass through zombies in other lanes | Fixed in code | Only star projectiles ignored the lane; swords and other projectiles sent off-lane did not |
| 8 | Star Nut never fires stars when damaged | Fixed in code | Nothing called its shooting code |
| 9 | Star projectiles never damage anything | Fixed in code | All 25 star prefabs were saved with the captured-by-Blover orbit flag on; an orbiting star cannot hit |

## How the screen is filled

The game keeps its 16:9 frame, now using the full screen height, so nothing is stretched or cropped.
`LetterboxBackdrop` draws the rest of the lawn beside it in levels, and the dimmed menu artwork in menus.
Buttons and touch stay inside the frame, clear of the Dynamic Island.

Possible rough edges to look for:

- Black slivers at the sides if the camera pans past the artwork, or with a large camera Size.
- Pause and pop-up dimming covers only the frame, not the sides.
- The scenery is drawn twice, which may cost frame rate in crowded levels.
- Editor tests that expect the frame to sit above the home indicator have not been run or updated.

## Still to verify on the device

- Star Nut fires five stars when a zombie bites it.
- Starfruit plants shoot up, down, left, up-right and down-right.
- Star Puff's mini-stars flash and damage zombies above, below and behind it.
- Press and hold a plant in the Almanac to see its recipes (it was right-click only).
- Every zombie type shows, and sways, in the preview while picking seeds.
- Winning (or having won) Chompzilla Challenge unlocks Chompzilla elsewhere.
- A chosen camera Size persists into the next level.
- Almanac Gold, Iron and Tower filters list plants.
- No bars in a level or in the menus; zombies walk in from the right edge.

## Known gaps

- Lumos levels: several Lantern plants gave none; now they do per the Almanac; not yet played.
- Meteors (Stardrop, Starfruit Emperor, and every meteor's 180-star burst) now follow the original's code; not yet played.
- Almanac descriptions stopped scrolling early: the scroll area now sizes to the text; not yet checked on screen.
- Pumpkin shells drawn over their plants: back halves now sit behind, and sorting groups follow the lawn order; not yet checked on screen.
- Frame drops with many projectiles (Threepeater + Pumpkin, Starfruit + Ice-shroom): Pumpkin cause fixed; played smoothly on the iPhone 15 afterwards. See item 9 in `REFACTORING.md`.
- Cinder Cob Cannon: the Twin Inferno-nut volley and meteor are a best guess from the Almanac text; not played.
- The other super Gatling (`Ulti_bigGatling`): its ultimate-move animation events have no code.
- Camo-shroom (ScaredyBlover): no code found for its camouflage ability.
- The Exit button does nothing: iOS apps do not quit themselves.
- The custom level and event editors still have right-click-only actions.

## Second round of 2026-12-29 (not yet played on the phone)

- Mecha Gargantuar only nibbled on contact. It now crushes plants as the original does.
- A frame and a "Next tap: ... [Cancel]" banner show while a tool, seed or cannon is in hand.
- Help was blank and the missions and synergy lists were built from the same off-screen holder.
  `MenuScrollLayout` places rows for these and for Statistics.
- The bug report no longer goes to the clipboard. Errors and screens are written to
  `Documents/bug-reports/session.log`; `../pullreports.sh` copies them off the phone over Wi-Fi.
- Garden: hidden until 5-9 is beaten, as in the original.
- Note icon on x-9 levels: there is no note text or note screen in this build or in the original.

## Zombie preview cause

Lineup copies left the Animator's root motion off, so it moved each zombie back to the spot it was
bound at (the lawn's centre, behind the seed picker). Confirmed on the iPhone by logging positions.

## Checked, no fault found

- Every projectile a plant names is registered, has a bullet class, and that class's hit code applies damage (static check, not played).
- Chrono Pea, the portal cabbage and the Evil Peashooter deal no damage by design.
- Every literal `Resources.Load` path exists.
- Games steered with W, A, S, D have on-screen keys or swipes; hammer types can be picked from cards.
- Every challenge level that unlocks a plant has a button in a menu.
- No button in the game's menu prefabs points at a missing method.
- Every visible settings toggle is read by the game.
- From the comparison with the original (not yet played): balloons now use the original's flying status, so Squash, mines and Tangle Kelp leave them alone; ordinary shots ignore diggers and leapers; Melon Pumpkin adds its melon; pults bounce off Cabbage/Emerald Umbrellas; attack-speed buffs reach pults, cacti and spikes.
- Still open from that audit: Magnet-shroom takes the wrong armor (legacy and newer prefabs number armor differently); producers other than Sunflower keep producing while frozen.
- Combat fixes from the original (not yet played): headless zombies still stop shots and bleed out at the original rate; ground attacks skip balloons, diggers and submerged zombies; Threepeater side peas stay in their lane and no longer pop balloons; rear peas pass screen doors; Magnet-shroom no longer takes newspapers.
- Still open: buttered zombies show no butter; true damage skips armor; Squash can instant-kill leader zombies.
- Fusion rules from the original (not yet played): Super Star, Pumpkin, Melon, Umbrella and Spruce need their challenge cleared; the HypnoQueen buff unlocks HypnoQueen; some results no longer set off the added plant's burst; shooting levels refuse fusion.
- Game flow from the original (not yet played): damage perks now apply; Curse travel and skin levels give their extra sun; points start at 500; graves empty on the final wave; Last Stand rests after each flag with 60 suns and a Start Round button; Super Random has Next Wave buttons; the Single challenge sends its first box after 3 s.
- Still open: several travel buffs/debuffs have no code (revive, price x3, wounds); challenge card bans; Happy Random re-rolls wrongly.
- Also fixed (not yet played): true damage strips armor; Squash cannot outright kill leader zombies; travel revive, triple price, permanent wounds and +20% attack now work outside custom travel; frozen producers and Magnet-shroom stay frozen.
- Happy Random (not yet played): the hand refreshes after 3 minutes, then every 90 s (60 s from wave 60), with matching card art, and zombies toughen as the level goes on. The original's four separate levelled card slots are still missing.
- Also: mind-controlled bites get their travel buff, and the lighting buff now carries to later boards.
- Buttered zombies now show butter on their head (not yet seen on screen; size and position may need adjusting).
- Challenge and survival seed bans and prices now follow the original's table (not yet played). Levels 15/17/39 offer all six present cards again; Seed Rain, Last Stand, Loon, Random Mix and the tower-defence levels ban cards. Shooting levels still use the port's own lists.
- Also: the 1800 bonus-damage travel buff works, the Snow Pea talent freezes for 2 s, and kelp grabs can no longer kill a boss outright.
- Roof levels (not yet played): aiming on the sloped half no longer picks the wrong row, the six-row roof has its slope, pots stand on the ground and plants sit in them.
- Chinese text no longer shows before the English (labels are translated as they are drawn; legacy UI text and picture text still wait for the periodic scan).
- Added English almanac entries for the 20 plants that had none.
- Vases, graves, craters and ladders now stand where the original puts them in the lane (they were too low).
- Challenge levels now load the board the original gives them (about 80 were on the wrong one, mostly the 5-row day lawn). The Stardrop challenge is a 6-row foggy night pool again. Pool, roof and snow boards start with 300 sun. None of this has been played.
- The angry newspaper shooter no longer speeds up by half.
- Ultimate Fume and Hypno Emperor had no plant behaviour: their prefabs pointed at settings classes with the same names. Fixed; not played.
- I, Zombie levels showed the shovel and glove; they are hidden now, as in the original.
- Main menu tombstone: a tap could open the button above or below. Taps now follow each stone's outline.
- Roof rows were spaced 1.67 apart; the original's and the painted tiles are about 1.45.
- Straight shots flew through the roof. As in the original, a shot on the sloped half now hits the tiles once the roof has risen 0.3 under it (about 1.4 units of travel); lobbed shots are unaffected. Not yet played.
- Two shots hung in the air because a bullet number had been passed as a movement: the hypno cattail girl's aimed shot (and its normal shots used the wrong projectile) and the little cabbage squash's throw. Both now use the original's projectile and movement. Not yet played.
- A plant could not be put in a flower pot without fusing with the pot. A free layer now takes a normal planting, as in the original.

## Round of 2026-12-29 (not yet played on the phone)

- Letters missing from buttons ("esume", "estart"): the translator hid each label for a frame by clearing its mesh, which also dropped the material of letters on a second font sheet. It now makes them transparent.
- Statistics screen blank: the cards were placed off the left edge of the screen. They now fill the list; an empty list says so.
- Roof flat section: tapping a tile planted one row down. Tap rows now follow the painted tiles.
- Basketball catapult shots sank off the board on the bottom row: they now lob at the target, as in the original.
- Bungee zombies: drop, grab and leave like the original, and always ask the umbrella leaf first.
- Sun was produced in I, Zombie and other no-sun levels: blocked at the one place sun is created, with the original's exceptions.
- Potato mine + peashooter death burst flew in the wrong mode: the peas now keep their own heading (tested). Statistics percentages read ten times too large.
- Seed bank and plant picker are larger; shovel, glove and hammer move to the left edge.
- New "Report Bug" button in the pause menu (or a three-finger tap anywhere): saves a report and screenshot to `bug-reports/` and copies the text.
- Ice starfruit (five spiralling stars, x4 on frozen zombies) matches the original's code. Its damage and fire rate could not be compared: the original's data is compressed.

## Upstream bugs (the original has them too; candidates to fix)

- The big Gatling (`Ulti_bigGatling`) has ultimate-move animations with no code behind them, so the move never happens. Fixing it means designing the attack from its Almanac text.
- The other animation gaps allowed in `AnimationEventTests` appear harmless: those plants and zombies act from other code. Judged from the code, not played.

## Third round of 2026-12-29

Fixed
- Conveyor cards were charged the daytime mushroom surcharge (`CardUI.IsFree`).
- BigPool: five water lanes over one grass lane, framed to the painting so the top lane is visible.
- Imitater never transformed (its timer was never started).
- Torch-converted shots froze: Ice Star's spiral is now `SpiralBulletMover`, which torches hand on; a straight shot no longer also homes.
- Golden bean: prices for 923/1142/1148 match the original; four skills hid `Plant.SuperSkill` instead of overriding it.
- Star Threepeater threw when firing (muzzle path). Pause button null reference. Two untranslated messages.

Open
- Zen Garden (fixed in the fourth round below except the Hover Garden).
- Challenge menu tile labels overflow.

## Fourth round of 2026-12-29: Zen Garden

Fixed
- Plant shop, as in the original: 32 plants for sale, 10000 coins each with the Wheelbarrow, placed in the first free pot; refresh and return.
- The money counter showed the big garden's wallet. Info opened Garden Defense instead of the help text.
- Potted plants were one sprite; they are now the whole animated plant.
- Seed bag page buttons pointed at the wrong component.
- Missing English strings; whole-message translation patterns now run before phrase patterns.

Open
- Hover Garden has no way in; the original's entry point is not yet identified.
- The garden buttons shift outward the first time a tool or prompt is used (`UISafeAreaAdapter` settles late), and long labels clip there.
- Seed bag paging is not tested in play.

## Fifth round of 2026-12-29: garden round trips and the top lane

Fixed
- Garden HUD changed size after returning from a shop or prompt: controls were measured before their layout ran (`UISafeAreaAdapter`).
- Tool Shop icons were a few pixels wide; an empty pot appeared in an empty garden; the magnifier popup was Chinese and hidden on the top row; button labels were cut off.
- The top lane slid under the seed bar: the battle camera now rises by the room left under the bottom lane.

Open
- Hover Garden has no way in. Seed bag paging is not tested in play.

## Sixth round of 2026-12-29: coins, tooltips, Odyssey English, doom shots

Fixed
- Garden tooltips drew under neighbouring pots.
- Silver and gold coin art was never registered, so lawn drops showed the Endoflame Coin.
- The Endoflame Coin was only banked if tapped before leaving the garden.
- Doom mushroom shots showed the "BOOM" splat: the texture pack matched names ignoring case.
- Odyssey mode (mostly Odyssey: Evolved) had no English: odyssey_strings.json and odyssey_regexs.json.

Open
- Odyssey English is checked on the route and first shop screens only.
- ConfrimBtn's sale and buy path mixes the two wallets; nothing sets its plant, so it looks unused.

## Seventh round: snow levels and snow plants

- Fixed: Ultimate Ice-shroom never attacked (its timer was never started). Ice Bean on a Snow Pea now makes the Magic Snow Pea; nothing else in the port could. Ultimate Tall-nut now heals on its 15 s timer (1500, read from the original). Snow adventure levels 7-9 use the five-row board the original gives them. None of this has been played by hand.
- Checked: the nine snow adventure lineups match the original. The board is ice, not water.
- Open: other plants whose timer the original starts and the port never does: the split peas and shooters (CherrySplit, SnowSplit, DoubleSnow, GarlicSplit, HypnoSplit, JalaPeashooter, JalaSplit), GoldMagnet, HypnoNut, Prismflower, SunMagnetShroom, SuperSeaShroom, UltimateCornFume, and several whose AttributeEvent is a placeholder heal (PotatoPuff, Pudding, PuffPumpkin, SeaNut, SmallUmbrella, ZombieEndoFlame, DoomPumpkin). Most attack through their own timers; each needs comparing with the original.
- Open: snowflakes are drawn over the black bars beside the board.
- Fixed: Ice Lotus, Water Aloes and about 18 other plants could not be planted or fused on land. The port kept its own list of water plants (from the wave manifests' isWater) that the original does not have; the original goes by each plant's categories, which match the port's data for all 781 plants read. All 713 non-water plants are now accepted on a grass tile.
- Fixed: about 190 Odyssey strings that stayed Chinese (modifier and investment descriptions). Checked by running every string from the travel scripts, dictionaries and prefabs through the translator; the cards have not been looked at on screen.
- Fixed: garden plants are fitted into their pots by what is drawn, and the need bubbles are full size and in front (they inherited the pot's one-third scale). Seen in the simulator with the phone's garden.
- Fixed: View Lawn could leave the seed picker hidden for good (pausing during its two-second preview). It now waits for a tap, as the original does.
- Fixed: garden tools now hit what is drawn (pot, plant or bubble, front row first); hover, magnifier, glove and wheelbarrow use the same rule. The need bubble no longer throws when it appears, an empty stock slot says to use the Tool Shop, and the tool label stays on screen. The report "can't do the tools" was not reproduced: watering, fertilizer, spray, music, glove and magnifier all worked in the simulator.
