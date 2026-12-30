using UnityEngine;

public class SuperHypnoGatling : SuperSnowGatling
{


    protected override int GetBulletType() => (int)CreateBullet.BulletType.Bullet_hypnoPea;

    protected override GameObject FireShot() => FireGatlingNormalShot();
}
