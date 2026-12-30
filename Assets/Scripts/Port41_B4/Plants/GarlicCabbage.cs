using UnityEngine;

public class GarlicCabbage : Cabbage
{
    protected override int GetBulletType()
    {
        return (int)CreateBullet.BulletType.Bullet_garlicCabbage;
    }
}
