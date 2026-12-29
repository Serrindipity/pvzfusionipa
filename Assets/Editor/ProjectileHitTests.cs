using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;
using Object = UnityEngine.Object;

/// <summary>Fires every registered projectile into a basic zombie and checks that it hurts.</summary>
public class ProjectileHitTests
{
    // Projectiles that one shot cannot be tested with, with the reason.
    private static readonly Dictionary<int, string> Skipped = new Dictionary<int, string>
    {
        { 192, "sky volley shell: never touches zombies; every eighth one calls down a meteor" },
    };

    [UnityTest]
    public IEnumerator StarMeteorsSplitIntoOneHundredAndEightyStars()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        PrepareBattle();

        var meteors = new (string name, int damage, Func<BigStar> create)[]
        {
            ("Timed Stardrop", 20, () => Board.Instance.CreateStardropMeteor(false)),
            ("Lumos Stardrop", 40, () => Board.Instance.CreateStardropMeteor(true)),
            ("Starfruit Emperor", 100, () => Board.Instance.CreateEmperorMeteor()),
        };
        foreach (var (name, damage, create) in meteors)
        {
            var scene = new Port41Round8BattleFixture();
            var meteor = create();
            meteor.transform.position = Vector3.zero;
            meteor.Crash();
            for (int frame = 0; frame < 12; frame++) yield return null;

            int stars = 0;
            foreach (var star in Object.FindObjectsOfType<Bullet_star>())
            {
                if (star.theBulletDamage == damage) stars++;
                Object.Destroy(star.gameObject);
            }
            Assert.That(stars, Is.EqualTo(180), name);
            scene.Dispose();
            yield return null;
        }
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator PeaMineBurstFliesOutInEveryDirection()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();
        PrepareBattle();
        var scene = new Port41Round8BattleFixture();
        var mine = CreatePlant.Instance.SetPlant(2, 2, (int)MixData.PlantType.PeaMine).GetComponent<PeaMine>();
        Vector2 origin = mine.shadow.transform.position;
        mine.DieEvent();

        var peas = Object.FindObjectsOfType<Bullet>();
        Assert.That(peas.Length, Is.EqualTo(36));
        foreach (var pea in peas) pea.Tick(0.25f);
        foreach (var pea in peas)
        {
            Vector2 travel = (Vector2)pea.transform.position - origin;
            Vector2 heading = pea.transform.right;
            Assert.That(Vector2.Distance(travel, heading * 1.5f), Is.LessThan(0.05f),
                $"pea heading {heading} moved {travel}");
        }
        foreach (var pea in peas) Object.Destroy(pea.gameObject);
        scene.Dispose();
        yield return new ExitPlayMode();
    }

    [UnityTest]
    public IEnumerator EveryProjectileDamagesAZombieItTouches()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        yield return new EnterPlayMode();

        PrepareBattle();

        var failures = new List<string>();
        int tried = 0;
        foreach (int id in GameAPP.bulletPrefab.GetRegisteredIds())
        {
            if (Skipped.ContainsKey(id) || GameAPP.bulletPrefab[id] == null) continue;
            tried++;
            var scene = new Port41Round8BattleFixture();
            Zombie zombie = null;
            Bullet shot = null;
            float before = 0f;
            string error = null;
            try
            {
                zombie = scene.Spawn(0, 0, 3f);
                zombie.enabled = false;
                before = zombie.CurrentAllHealth;
                var collider = zombie.GetComponent<Collider2D>();
                Vector3 at = collider.bounds.center;
                var made = CreateBullet.Instance.SetBullet(at.x, at.y, 0, id, BulletMoveWay.MoveRight);
                shot = made.GetComponent<Bullet>();
                if (shot.theBulletDamage <= 0) shot.theBulletDamage = 20;
                Touch(shot, zombie, collider);
            }
            catch (Exception e)
            {
                error = (e is TargetInvocationException t ? t.InnerException : e)?.ToString();
            }

            // Some projectiles deal their damage a little after touching. Batch-mode frames can be very
            // short, so wait for game time as well as frames.
            float until = Time.time + 1.5f;
            for (int frame = 0; frame < 30 || Time.time < until; frame++)
            {
                if (zombie != null && Harmed(zombie, before)) break;
                yield return null;
            }

            if (zombie != null && !Harmed(zombie, before))
            {
                string what = shot != null ? $"{shot.GetType().Name}, refusal {shot.LastRefusal}" : "gone";
                failures.Add($"{id}: {GameAPP.bulletPrefab[id].name} ({what}){(error == null ? "" : " " + error.Split('\n')[0])}");
            }
            else if (zombie == null && error != null)
                failures.Add($"{id}: {GameAPP.bulletPrefab[id].name} {error.Split('\n')[0]}");

            if (shot != null) Object.Destroy(shot.gameObject);
            scene.Dispose();
            yield return null;
        }

        Debug.Log($"[Projectile check] tried {tried}, did no damage: {failures.Count}\n{string.Join("\n", failures)}");
        yield return new ExitPlayMode();
        Assert.That(tried, Is.GreaterThan(100), "The projectile registry did not load.");
        Assert.That(failures, Is.Empty, string.Join("\n", failures));
    }

    private static void PrepareBattle()
    {
        // Unrelated errors from placeholder scene content are reported per projectile below.
        LogAssert.ignoreFailingMessages = true;
        var camera = new GameObject("Test camera", typeof(Camera), typeof(AudioListener)) { tag = "MainCamera" };
        camera.transform.position = new Vector3(2f, 0f, -10f);
        camera.GetComponent<Camera>().orthographic = true;
        camera.GetComponent<Camera>().orthographicSize = 10f;
        typeof(GameAPP).GetMethod("LoadResources", BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, null);
        MixData.InitMixData();
        Port41ContentBootstrap.ResetForTests();
        Port41ContentBootstrap.ForceRegisterInEditorOrTests();
        Port41Round2PrefabTests.ProtectFontCachesDuringBatchValidation();
    }

    // Meets each kind of projectile's own condition for a hit before the contact.
    private static void Touch(Bullet shot, Zombie zombie, Collider2D collider)
    {
        switch (shot)
        {
            case TrackBullet:               // homing: hits only the zombie it locked on to
                shot.zombie = zombie.gameObject;
                FindMethod(shot.GetType(), "OnTriggerStay2D").Invoke(shot, new object[] { collider });
                return;
            case Bullet_lunarEssence:       // acts where it lands, not on contact
                shot.HitLand();
                return;
            case Bullet_ironPea_air:        // anti-air only
                zombie.theStatus = (int)ZombieStatus.Flying;
                break;
            case Bullet_smallIceSpark_sp:   // hurts only chilled or frozen zombies
                zombie.SetCold(5f);
                break;
        }
        FindMethod(shot.GetType(), "OnTriggerEnter2D").Invoke(shot, new object[] { collider });
    }

    private static bool Harmed(Zombie zombie, float healthBefore)
        => zombie.CurrentAllHealth < healthBefore || zombie.theStatus == (int)ZombieStatus.Dying
            || zombie.GetComponentInChildren<TimeBomb>() != null;   // damage follows six seconds later

    private static MethodInfo FindMethod(Type type, string name)
    {
        for (; type != null; type = type.BaseType)
        {
            var method = type.GetMethod(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
                | BindingFlags.DeclaredOnly, null, new[] { typeof(Collider2D) }, null);
            if (method != null) return method;
        }
        throw new MissingMethodException(name);
    }
}
