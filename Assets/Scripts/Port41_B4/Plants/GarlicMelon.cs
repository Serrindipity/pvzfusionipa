using UnityEngine;

public class GarlicMelon : Melonpult
{
    protected override int GetBulletType()
    {
        return (int)CreateBullet.BulletType.Bullet_garlicMelon;
    }
}
