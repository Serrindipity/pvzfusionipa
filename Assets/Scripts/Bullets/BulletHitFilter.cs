using System;
using UnityEngine;

/// <summary>Why a projectile did not hit what it touched.</summary>
public enum HitRefusal
{
    None,
    NotALiveEnemy,
    OtherLane,
    NotItsTarget,
    OutOfReach,     // airborne, submerged, underground or vaulting, and this shot cannot reach that
    Orbiting,
    AlreadySpent
}

/// <summary>Target rules for projectiles with an explicit allegiance and flight policy.</summary>
public static class BulletHitFilter
{
    [Flags]
    private enum HitCondition
    {
        SameRow = 1,
        TargetOnly = 2,
        Ground = 4,
        Airborne = 8,
        Submerged = 16,
        Underground = 32
    }

    internal static bool CanHit(Bullet bullet, Zombie target, BulletMoveWay? movement = null)
        => Refusal(bullet, target, movement) == HitRefusal.None;

    internal static HitRefusal Refusal(Bullet bullet, Zombie target, BulletMoveWay? movement = null)
        => bullet == null ? HitRefusal.NotALiveEnemy
            : MatchMovement(bullet, target, movement ?? bullet.HitMoveWay, searching: false);

    internal static bool CanSearch(Bullet bullet, Zombie target)
        => MatchMovement(bullet, target, bullet.HitMoveWay, searching: true) == HitRefusal.None;

    private static HitCondition Conditions(Bullet bullet, BulletMoveWay movement)
    {
        const HitCondition ground = HitCondition.Ground;
        const HitCondition sameRow = HitCondition.SameRow;
        switch (movement)
        {
            case BulletMoveWay.Track:
                return ground | HitCondition.Airborne | HitCondition.TargetOnly;
            case BulletMoveWay.SmoothTrack:
                return ground | HitCondition.TargetOnly;
            case BulletMoveWay.Throw:
                return sameRow | ground | HitCondition.Submerged;
            case BulletMoveWay.Fly:
                return sameRow | ground | HitCondition.Airborne;
            case BulletMoveWay.Cannon:
                return ground | HitCondition.Airborne | HitCondition.Submerged | HitCondition.Underground;
            case BulletMoveWay.Free:
            case BulletMoveWay.Sin:
            case BulletMoveWay.MoveRight_threePeater:
                return ground;
            default:
                return ground | (bullet.FreeAim ? 0 : sameRow) |
                    (bullet is Bullet_ironPea_air ? HitCondition.Airborne : 0);
        }
    }

    private static HitRefusal MatchMovement(Bullet bullet, Zombie target, BulletMoveWay movement, bool searching)
    {
        if (!IsOpposingLiveTarget(bullet, target) || (searching && target.beforeDying))
            return HitRefusal.NotALiveEnemy;

        HitCondition conditions = Conditions(bullet, movement);
        if ((conditions & HitCondition.SameRow) != 0 && target.theZombieRow != bullet.theBulletRow
            && (searching || target is not ZombieBoss))
            return HitRefusal.OtherLane;
        if (!searching && (conditions & HitCondition.TargetOnly) != 0 && target.gameObject != bullet.zombie)
            return HitRefusal.NotItsTarget;

        return (conditions & TargetCondition(target)) != 0 ? HitRefusal.None : HitRefusal.OutOfReach;
    }

    private static HitCondition TargetCondition(Zombie target)
    {
        switch ((ZombieStatus)target.theStatus)
        {
            case ZombieStatus.Flying:
                return HitCondition.Airborne;
            case ZombieStatus.Snokle_inWater:
                // Several older flying prefabs still use this status value.
                return target is BalloonZombie || TypeMgr.IsAirZombie((ZombieType)target.theZombieType)
                    ? HitCondition.Airborne : HitCondition.Submerged;
            case ZombieStatus.Miner_digging:
                return HitCondition.Underground;
            default:
                if (!Lawnf.InPcLandStatus(target.theStatus)
                    || (target is PolevaulterZombie jumper && jumper.polevaulterStatus == 1))
                    return 0;
                return TypeMgr.IsAirborneZombie(target) ? HitCondition.Airborne : HitCondition.Ground;
        }
    }

    private static bool IsOpposingLiveTarget(Bullet bullet, Zombie target)
        => bullet != null && target != null && target.theHealth > 0f && target.gameObject.activeInHierarchy
            && !target.IsAwaitingVisibleEntrance && bullet.isZombieBullet == target.isMindControlled;

    public static bool CanHitZombie(Bullet bullet, Zombie target, bool sameLane = true, bool allowAirborne = false)
        => ZombieRefusal(bullet, target, sameLane, allowAirborne) == HitRefusal.None;

    public static HitRefusal ZombieRefusal(Bullet bullet, Zombie target, bool sameLane = true, bool allowAirborne = false)
    {
        if (!IsOpposingLiveTarget(bullet, target))
            return HitRefusal.NotALiveEnemy;
        if (sameLane && bullet.theBulletRow != target.theZombieRow)
            return HitRefusal.OtherLane;

        int status = target.theStatus;
        if (status == 1)
            return HitRefusal.NotALiveEnemy;
        if (status == 3 || status == 9 || (target.theZombieType == 17 && status == 7)
            || (!allowAirborne && TypeMgr.IsAirborneZombie(target))
            || (target is PolevaulterZombie jumper && jumper.polevaulterStatus == 1))
            return HitRefusal.OutOfReach;

        return HitRefusal.None;
    }

    public static bool CanHitGroundZombie(Zombie target)
    {
        if (target == null || target.theHealth <= 0 || !target.gameObject.activeInHierarchy
            || target.isMindControlled || target.IsAwaitingVisibleEntrance || TypeMgr.IsAirborneZombie(target))
            return false;

        switch ((ZombieStatus)target.theStatus)
        {
            case ZombieStatus.Dying:
            case ZombieStatus.Pol_jump:
            case ZombieStatus.Snokle_inWater:
            case ZombieStatus.Dolphinrider_jump:
            case ZombieStatus.Flying:
            case ZombieStatus.Miner_digging:
            case ZombieStatus.Miner_rising:
            case ZombieStatus.Imp_fly:
            case ZombieStatus.Polo_bigJump:
            case ZombieStatus.Boss:
            case ZombieStatus.Bungi_down:
            case ZombieStatus.Bungi_up:
            case ZombieStatus.Bungi_awake:
                return false;
            default:
                return true;
        }
    }

    public static bool TryResolveZombie(Collider2D contact, out Zombie target)
    {
        target = contact != null ? contact.GetComponentInParent<Zombie>() : null;
        return target != null;
    }

    public static bool TryGetAimPoint(Zombie target, out Vector2 point)
    {
        if (target != null)
        {
            var collider = target.GetComponent<Collider2D>();
            if (collider != null && collider.enabled && collider.gameObject.activeInHierarchy)
            {
                point = collider.bounds.center;
                return true;
            }
            foreach (var part in target.GetComponentsInChildren<Collider2D>())
            {
                if (!part.enabled) continue;
                point = part.bounds.center;
                return true;
            }
        }
        point = default;
        return false;
    }
}
