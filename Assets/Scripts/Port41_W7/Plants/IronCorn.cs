using UnityEngine;

public class IronCorn : Cornpult
{
    protected override int GetBulletType() => (int)CreateBullet.BulletType.Bullet_kernal_iron;

    protected override int GetBulletType2() => (int)CreateBullet.BulletType.Bullet_butter_iron;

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
