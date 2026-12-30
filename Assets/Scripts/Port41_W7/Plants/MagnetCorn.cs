using UnityEngine;

public class MagnetCorn : Cornpult
{
    protected override int GetBulletType() => (int)CreateBullet.BulletType.Bullet_kernal_magnet;

    protected override int GetBulletType2() => (int)CreateBullet.BulletType.Bullet_butter_magnet;

    protected override int GetButterDamage() => attackDamage + 20;

    public override GameObject AnimShoot2()
    {
        GameObject shot = base.AnimShoot2();
        if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
        {
            bullet.Damage = GetButterDamage();
            bullet.fromType = (MixData.PlantType)thePlantType;
        }
        return shot;
    }
}
