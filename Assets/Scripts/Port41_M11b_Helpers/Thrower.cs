using UnityEngine;

public class Thrower : Shooter
{
    public float flightTime = 1.5f;

    protected override void Awake()
    {
        base.Awake();
        if (flightTime <= 0f) flightTime = 1.5f;
    }

    protected virtual bool CheckRange(Zombie zombie)
    {
        return zombie != null && zombie.theStatus != 1 && !zombie.isMindControlled && zombie.theZombieRow == thePlantRow;
    }

    protected virtual bool DetactiveEnermy() => ThrowerSearchZombie() != null;

    /// <summary>A Cabbage or Emerald Umbrella ahead in this row, which a lob can be bounced off.</summary>
    protected Plant FindUmbrella(Vector2 muzzle)
    {
        Plant nearest = null;
        foreach (var plant in Lawnf.GetAllPlants(board))
            if (plant != this && plant.thePlantRow == thePlantRow && plant.thePlantColumn >= thePlantColumn
                && plant.thePlantType is (int)MixData.PlantType.EmeraldUmbrella or (int)MixData.PlantType.CabbageUmbrella
                && plant.transform.position.x > muzzle.x
                && (nearest == null || plant.thePlantColumn < nearest.thePlantColumn))
                nearest = plant;
        return nearest;
    }

    protected override int GetBulletType() => (int)CreateBullet.BulletType.Bullet_pea;
    protected virtual int GetBulletType2() => GetBulletType();

    protected override GameObject SearchZombie() => ThrowerSearchZombie()?.gameObject;

    protected virtual Zombie ThrowerSearchZombie()
    {
        if (board == null || board.zombieArray == null) return null;
        Zombie nearest = null;
        float bestX = float.MaxValue;
        for (int i = 0; i < board.zombieArray.Count; i++)
        {
            var go = board.zombieArray[i];
            if (go == null || !go.TryGetComponent<Zombie>(out var z) || !ThrowSearchZombie(z) || !CheckRange(z)) continue;
            if (z.theZombieRow == thePlantRow && z.transform.position.x >= transform.position.x - 0.5f && z.transform.position.x < bestX)
            {
                bestX = z.transform.position.x;
                nearest = z;
            }
        }
        return nearest;
    }

    public static bool ThrowSearchZombie(Zombie zombie)
    {
        return zombie != null && !zombie.isMindControlled && !zombie.beforeDying && !zombie.IsAwaitingVisibleEntrance
            && zombie.TryGetComponent<Collider2D>(out var collider) && collider.enabled && Lawnf.ThrowLandStatus(zombie);
    }

    protected override Bullet Shoot1()
    {
        var shot = ThrowOwnShot();
        MelonShoot();
        return shot;
    }

    /// <summary>The thrower's own lob, without a Melon Pumpkin's bonus.</summary>
    protected Bullet ThrowOwnShot()
    {
        var target = ThrowerSearchZombie();
        var shot = LaunchLob(target, GetBulletType(), attackDamage, thePlantRow);
        if (shot != null)
        {
            AimAtUmbrella(shot);
            UniqueEffect(shot);
        }
        return shot;
    }

    protected override Bullet Shoot2()
    {
        var shot = LaunchLob(ThrowerSearchZombie(), GetBulletType2(), attackDamage, thePlantRow);
        if (shot != null) UniqueEffect2(shot);
        return shot;
    }

    protected virtual Bullet ShootZombie(Zombie target) =>
        target == null ? null : LaunchLob(target, GetBulletType(), attackDamage, target.theZombieRow);

    protected Bullet LaunchLob(Zombie target, int projectile, int damage, int row)
    {
        if (board == null) return null;
        var muzzle = Port41BulletHelper.GetShootOrigin(transform, shoot, new Vector3(.35f, .75f));
        var go = Port41BulletHelper.SpawnLobbedBullet(muzzle.x, muzzle.y, row, target != null ? target.gameObject : null,
            projectile, damage, 1.6f, flightTime);
        if (go == null || !go.TryGetComponent<Bullet>(out var shot)) return null;
        shot.Damage = damage;
        shot.parentPlant = gameObject;
        shot.fromType = (MixData.PlantType)thePlantType;
        return shot;
    }

    private void AimAtUmbrella(Bullet shot)
    {
        Plant umbrella = FindUmbrella(shot.transform.position);
        if (umbrella == null || !shot.TryGetComponent<Port41LobbedBulletMover>(out var arc)) return;
        Vector3 catchPoint = umbrella.transform.position + Vector3.up * .75f;
        arc.InitArc(shot.transform.position, catchPoint, null, 1.6f, flightTime);
    }

    /// <summary>A Melon Pumpkin around the thrower adds a melon of its own to every attack.</summary>
    protected void MelonShoot()
    {
        var pumpkin = GetProtectingPumpkin();
        if (pumpkin == null || pumpkin.thePlantType != (int)MixData.PlantType.MelonPumpkin) return;
        const int Melon = 59;
        int damage = pumpkin.attackDamage > 0 ? pumpkin.attackDamage : 80;
        LaunchLob(ThrowerSearchZombie(), Melon, damage, thePlantRow);
    }

    protected override void PlantShootUpdate()
    {
        if (GameAPP.theGameStatus != 0) return;
        UpdateAttackCountDown(Time.deltaTime * Mathf.Max(0.1f, thePlantSpeed));
        if (thePlantAttackCountDown <= 0f)
        {
            thePlantAttackCountDown = Mathf.Max(0.25f, thePlantAttackInterval + Random.Range(-0.15f, 0.15f));
            if (DetactiveEnermy())
            {
                if (anim != null) anim.SetTrigger("shoot");
                else AnimShoot();
            }
        }
    }
    protected virtual void SetShoot() { AnimShoot(); }
    protected virtual void UniqueEffect(Bullet bullet) { }
    protected virtual void UniqueEffect2(Bullet bullet) { }

    protected override GameObject FireShot()
    {
        var b = Shoot1();
        return b != null ? b.gameObject : null;
    }
}
