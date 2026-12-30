public class MoneyCabbage : Cabbage
{
    protected override int GetBulletType() => thePlantType == (int)MixData.PlantType.SilverCabbage ? (int)CreateBullet.BulletType.Bullet_silverCabbage : (int)CreateBullet.BulletType.Bullet_goldCabbage;

    public void AnimSuperShoot()
    {
        foreach (var enemy in Lawnf.GetAllZombies(board))
            if (ThrowSearchZombie(enemy)) ShootZombie(enemy);
    }

    protected override Bullet ShootZombie(Zombie target)
    {
        var shot = base.ShootZombie(target);
        if (shot is Bullet_silverCabbage cabbage) cabbage.miusa = true;
        return shot;
    }
}
