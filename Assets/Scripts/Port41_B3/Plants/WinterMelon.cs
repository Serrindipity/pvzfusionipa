using UnityEngine;

public class WinterMelon : Melonpult
{
    protected override int GetBulletType()
    {
        return (int)CreateBullet.BulletType.Bullet_winterMelon;
    }
}
