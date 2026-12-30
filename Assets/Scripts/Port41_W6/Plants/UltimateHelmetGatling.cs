using UnityEngine;

public class UltimateHelmetGatling : SuperGatling
{
    private const int HelmetProjectile = (int)CreateBullet.BulletType.Bullet_helmetPea_black;
    private const int GiantHelmetProjectile = (int)CreateBullet.BulletType.Bullet_helmetPea_black_big;


    protected override int GetBulletType() => HelmetProjectile;

    public override void AttributeEvent()
    {
        if (!Lawnf.TravelAdvanced(AdvBuff.Shooting_黑大哥质变))
        {
            base.AttributeEvent();
            return;
        }

        if (!CanRunGatling) return;
        FireGatlingProjectile(GetGatlingMuzzle(), GiantHelmetProjectile, attackDamage * 10);
        if (timer == 0f && !keepShooting)
            SetNextBurstShot();
        else
            this.SetAttributeCountdown(0.2f);
    }
}
