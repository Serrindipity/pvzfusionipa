using System.Collections.Generic;
using UnityEngine;

public class IceStar : StarFruit
{
    protected override void Awake()
    {
        base.Awake();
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
        EvolutionSnowSystem.RegisterSnowImmunePlant(this);
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected override int GetBulletType() => (int)CreateBullet.BulletType.Bullet_doomCactus;

    protected override GameObject FireShot()
    {
        Bullet first = Shoot1();
        return first != null ? first.gameObject : null;
    }

    protected override GameObject SearchZombie()
    {
        if (this == null) return default;
        var z = Lawnf.GetNearestZombie(transform.position, -1, 14f);
        return (z != null && Lawnf.InLandStatus(z.theStatus)) ? z.gameObject : null;
    }

    public new virtual Bullet Shoot1()
    {
        if (board == null || GameAPP.bulletPrefab[(int)CreateBullet.BulletType.Bullet_star_ice] == null)
            return null;

        Transform origin = transform.Find("Starfruit_body");
        Vector3 position = origin != null ? origin.position : transform.position;
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
        Bullet first = null;
        for (int angle = 0; angle < 360; angle += 72)
        {
            GameObject instance = Port41BulletHelper.SpawnBullet(position.x, position.y, thePlantRow, (int)CreateBullet.BulletType.Bullet_star_ice, BulletMoveWay.External, attackDamage);
            if (instance == null || !instance.TryGetComponent<Bullet>(out var bullet))
                continue;

            bullet.fromType = (MixData.PlantType)thePlantType;
            bullet.parentPlant = gameObject;
            bullet.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            if (first == null)
                first = bullet;
            SpiralBulletMover.Attach(bullet);
        }

        return first;
    }
}
