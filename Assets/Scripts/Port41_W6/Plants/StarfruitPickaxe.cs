public class StarfruitPickaxe : StarFruit
{
    protected override int GetBulletType() => (int)CreateBullet.BulletType.Bullet_pickaxeStar;

    // The pickaxe star ignores incoming damage.
    public override void TakeDamage(int damage) { }
}
