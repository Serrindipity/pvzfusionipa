using UnityEngine;

public class IceCattail : CattailPlant
{
    protected override GameObject FireShot() => Shoot1()?.gameObject;

    protected override Bullet Shoot1() => ShootTrackingProjectile("Shoot", (int)CreateBullet.BulletType.Bullet_iceTrack, 68);
}
