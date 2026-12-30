using UnityEngine;

public class FireMelon : Melonpult
{
    protected override int GetBulletType()
    {
        return (int)CreateBullet.BulletType.Bullet_fireMelon;
    }
}
