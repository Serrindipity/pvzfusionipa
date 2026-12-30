using UnityEngine;

public class GarlicCorn : Cornpult
{
    protected override int GetBulletType()
    {
        return (int)CreateBullet.BulletType.Bullet_garlicKernal;
    }

    protected override int GetBulletType2()
    {
        return (int)CreateBullet.BulletType.Bullet_garlicButter;
    }

    protected override int GetButterDamage()
    {
        return 60;
    }
}
