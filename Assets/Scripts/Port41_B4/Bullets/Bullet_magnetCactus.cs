using UnityEngine;

public class Bullet_magnetCactus : Bullet_cactus
{
    protected override void HitZombie(GameObject zombie)
    {
        if (zombie != null && zombie.TryGetComponent<Zombie>(out var target))
        {
            switch (target.theFirstArmorType)
            {
                case 10:
                    theBulletDamage = Mathf.Max(500, theBulletDamage * 10);
                    break;
                case 2:
                case 4:
                case 7:
                case 8:
                    theBulletDamage *= 2;
                    break;
                default:
                    if (TypeMgr.HasMetalShield(target))
                        theBulletDamage *= 2;
                    break;
            }
        }
        base.HitZombie(zombie);
    }

    public override void HitLand() => base.HitLand();
}
