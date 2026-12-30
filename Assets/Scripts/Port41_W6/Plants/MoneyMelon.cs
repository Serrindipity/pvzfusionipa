using UnityEngine;

public class MoneyMelon : Melonpult
{
    protected override int GetBulletType() => thePlantType == (int)MixData.PlantType.SilverMelon ? (int)CreateBullet.BulletType.Bullet_silverMelon : (int)CreateBullet.BulletType.Bullet_goldMelon;

    public void AnimSuperShoot()
    {
        var muzzle = transform.Find("Shoot");
        var go = CreateBullet.Instance.SetBullet(muzzle.position.x, muzzle.position.y, thePlantRow, (int)CreateBullet.BulletType.Bullet_goldMelonCannon, BulletMoveWay.Cannon);
        if (go != null && go.TryGetComponent<Bullet>(out var bullet))
        {
            bullet.Damage = attackDamage;
            bullet.fromType = (MixData.PlantType)thePlantType;
            bullet.parentPlant = gameObject;
            if (bullet is Bullet_cannon cannon) cannon.LaunchAt(shadow.transform.position, board.roadNum);
        }
        GameAPP.PlaySound(Random.Range(3, 5));
        if (!Lawnf.TravelAdvanced(12018)) return;
        foreach (var enemy in Lawnf.GetAllZombies(board))
            if (ThrowSearchZombie(enemy) && Lawnf.InLandStatus(enemy))
                LaunchLob(enemy, 82, attackDamage, enemy.theZombieRow);
    }
}
