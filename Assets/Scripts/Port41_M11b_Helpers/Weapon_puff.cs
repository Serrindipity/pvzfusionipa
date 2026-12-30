using UnityEngine;

public class Weapon_puff : PlayerWeapon
{
    protected override void Shoot()
    {
        Vector3 pos = player != null && player.center != null ? player.center.position : transform.position;
        int row = Lawnf.GetRowFromY(pos.x, pos.y);
        int count = Mathf.Clamp(shootCount, 1, 5);
        for (int i = 0; i < count; i++)
        {
            float spread = (i - (count - 1) * 0.5f) * 10f;
            var go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, row, (int)CreateBullet.BulletType.Bullet_puff, BulletMoveWay.MoveRight_threePeater, AttackDamage);
            if (go != null)
            {
                go.transform.rotation = Quaternion.Euler(0f, 0f, spread);
                if (go.TryGetComponent<Bullet>(out var b)) { b.theBulletDamage = AttackDamage; b.theMovingWay = BulletMoveWay.MoveRight_threePeater; }
            }
        }
        GameAPP.PlaySound((int)SoundType.Puff, 0.5f, 1.0f);
    }
}
