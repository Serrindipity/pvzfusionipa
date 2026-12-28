using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Animations call plant and zombie methods by name, and a missing method does nothing on screen.
/// Checks that every such event has someone to receive it.
/// </summary>
public class AnimationEventTests
{
    // Events the original game has no method for either.
    private static readonly HashSet<string> Unanswered = new HashSet<string>
    {
        "CornCaltrop.AnimAttack", "DoomZombie.AnimExplode", "GoldDoom.AnimExplode", "GoldHypnoDoom.AnimExplode",
        "UltimateHypnoDoom.AnimExplode", "Plant.AnimExplode", "Tower_sunmine.AnimMeshed", "DoomStar.AnimShoot",
        "SpreadFume.AnimShoot", "SpreadScaredyShroom.AnimShoot", "StarTorch.AnimShoot", "Submarine_a.AnimShoot",
        "Submarine_b2.AnimShoot", "Submarine_c2.AnimShoot", "UltimateIceShroom2.AnimShoot",
        "UltimateLevatation.AnimShoot", "UltimateSunflower.AnimShoot", "UltimateExplodeCannon.AnimSubShoot",
        "Ulti_bigGatling.StartBigShoot", "Ulti_bigGatling.OnBigShoot", "Ulti_bigGatling.EndBigShoot",
        "Ulti_bigGatling.ShootInterval", "EternalZombie_a.StartQuickMove", "EternalZombie_a.QuickMoveOver",
    };

    [Test]
    public void EveryPlantAndZombieAnimationEventHasAReceiver()
    {
        // Loading every prefab logs complaints that are not about animation events.
        UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true;
        var missing = new SortedSet<string>();
        int checkedAnimators = 0;
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Resources" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;
            foreach (var animator in prefab.GetComponentsInChildren<Animator>(true))
            {
                // Events are delivered to the scripts beside the animator. Previews and menu dolls have none.
                var scripts = animator.GetComponents<MonoBehaviour>().Where(script => script != null).ToArray();
                var unit = scripts.FirstOrDefault(script => script is Plant || script is Zombie);
                if (unit == null || animator.runtimeAnimatorController == null) continue;
                checkedAnimators++;
                foreach (var clip in animator.runtimeAnimatorController.animationClips.Where(c => c != null).Distinct())
                    foreach (var animationEvent in AnimationUtility.GetAnimationEvents(clip))
                    {
                        string key = $"{unit.GetType().Name}.{animationEvent.functionName}";
                        if (!string.IsNullOrEmpty(animationEvent.functionName) && !Unanswered.Contains(key)
                            && !scripts.Any(script => HasMethod(script.GetType(), animationEvent.functionName)))
                            missing.Add($"{key} ({path})");
                    }
            }
        }

        Assert.That(checkedAnimators, Is.GreaterThan(100), "The plant and zombie prefabs did not load.");
        Assert.That(missing, Is.Empty, "Animation events nothing receives:\n" + string.Join("\n", missing));
    }

    private static bool HasMethod(Type type, string name)
    {
        for (; type != null; type = type.BaseType)
            if (type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic
                    | BindingFlags.DeclaredOnly).Any(method => method.Name == name))
                return true;
        return false;
    }
}
