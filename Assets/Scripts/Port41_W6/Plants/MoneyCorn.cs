using UnityEngine;

public class MoneyCorn : Cornpult
{
    protected override int GetBulletType() => thePlantType == (int)MixData.PlantType.SilverCorn ? (int)CreateBullet.BulletType.Bullet_silverKernal : (int)CreateBullet.BulletType.Bullet_goldKernal;
    protected override int GetBulletType2() => thePlantType == (int)MixData.PlantType.SilverCorn ? (int)CreateBullet.BulletType.Bullet_silverButter : (int)CreateBullet.BulletType.Bullet_goldButter;

    public void AnimSuperShoot()
    {
        Zombie nearest = null;
        float shortest = float.PositiveInfinity;
        bool foundInRow = false;
        foreach (var enemy in Lawnf.GetAllZombies(board))
        {
            if (!ThrowSearchZombie(enemy)) continue;
            bool sameRow = enemy.theZombieRow == thePlantRow;
            if (foundInRow && !sameRow) continue;
            float distance = ((Vector2)(enemy.shadow.transform.position - shadow.transform.position)).sqrMagnitude;
            if (distance >= shortest && sameRow == foundInRow) continue;
            nearest = enemy;
            foundInRow = sameRow;
            shortest = distance;
        }
        if (nearest != null) ShootZombie(nearest);
    }

    protected override Bullet ShootZombie(Zombie target)
    {
        var shot = LaunchLob(target, 80, attackDamage / 2 * 15, target.theZombieRow);
        if (shot != null) UniqueEffect(shot);
        return shot;
    }
}
