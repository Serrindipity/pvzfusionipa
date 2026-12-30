public class DoubleCherry : Shooter
{
    protected override int GetBulletType() => (int)CreateBullet.BulletType.Bullet_cherry;

    protected override void Awake()
    {
        base.Awake();
        this.SetAttributeCountdown(15f);
    }
}
