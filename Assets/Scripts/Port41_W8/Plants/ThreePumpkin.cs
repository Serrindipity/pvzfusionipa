using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ThreePumpkin : Pumpkin
{
    private const float PeaInterval = 0.02f;
    private static readonly HashSet<int> ThreePeaterPlants = new HashSet<int>(
        Enum.GetValues(typeof(MixData.PlantType)).Cast<MixData.PlantType>()
            .Where(type => type.ToString().Contains("ThreePeater")).Select(type => (int)type));
    private float nextPea;

    protected override void Awake()
    {
        base.Awake();
        isPumpkin = true;
        isNut = true;
        Transform sh = transform.Find("Shoot");
        if (sh == null) sh = transform.Find("shoot");
        if (sh == null && transform.Find("Shadow") == null)
        {
            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
        }
    }

    protected override void Start()
    {
        base.Start();
        EventManager.AddListenerOnZombieTakeDamage(OnZombieTakeDamage, this);
    }

    public override void DieEventMustExecute(DieReason reason = DieReason.Default)
    {
        EventManager.RemoveOwner(this);
        EvolutionFogSystem.UnregisterLightPlant(this);
        if (board != null)
            AoeDamage.SmallBomb(transform.position, 2.0f, LayerMask.GetMask("Zombie"), thePlantRow, Port41ContentBootstrap.GetPlantAttackDamage(this, 300), thePlantType);
    }
    // Almanac: another plant's damage to a zombie in this lane or the next ones over produces one
    // pea on that zombie, at most once per 0.02 s, for 20% of that damage (four times as much again
    // for Threepeater plants).
    public virtual void OnZombieTakeDamage(DamageInfo info)
    {
        if (board == null || CreateBullet.Instance == null || GameAPP.theGameStatus != 0 || Time.time < nextPea) return;
        var zombie = info.zombie;
        if (zombie == null || zombie.board != board || Mathf.Abs(zombie.theZombieRow - thePlantRow) > 1
            || !Lawnf.InLandStatus(zombie.theStatus)) return;
        // Its own peas must not count, or each one would produce the next without end.
        int source = (int)info.thePlantType;
        if (source < 0 || source == (int)thePlantType) return;

        long damage = info.damage / 5;
        if (ThreePeaterPlants.Contains(source)) damage *= 4;
        if (damage <= 0) return;

        Vector2 at = zombie.Position + 0.7f * Vector2.up;
        var made = CreateBullet.Instance.SetBullet(at.x, at.y, zombie.theZombieRow,
            (int)CreateBullet.BulletType.Bullet_pea, BulletMoveWay.MoveRight);
        if (made == null || !made.TryGetComponent<Bullet>(out var pea)) return;
        pea.theBulletDamage = (int)Math.Min(damage, int.MaxValue);
        pea.fromType = (MixData.PlantType)thePlantType;
        nextPea = Time.time + PeaInterval;
    }
}
