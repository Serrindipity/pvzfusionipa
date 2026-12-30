using UnityEngine;

public class CattailPlant : CattailGirl
{
    protected override GameObject FireShot() => Shoot1()?.gameObject;

    protected override Bullet Shoot1() =>
        ShootTrackingProjectile("Shoot", GameAPP.bulletPrefab[(int)CreateBullet.BulletType.Bullet_cactus] != null ? 37 : 33);

    protected override Bullet Shoot2() => Shoot1();
}
