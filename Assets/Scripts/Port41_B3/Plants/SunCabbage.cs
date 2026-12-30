using UnityEngine;

public class SunCabbage : Cabbage
{
    protected override int GetBulletType()
    {
        return (int)CreateBullet.BulletType.Bullet_sunCabbage;
    }
}
