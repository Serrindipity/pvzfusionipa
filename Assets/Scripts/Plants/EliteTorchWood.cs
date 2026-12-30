using UnityEngine;

public class EliteTorchWood : Plant
{
	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (board == null || board != Board.Instance || collision == null
			|| !collision.TryGetComponent<Bullet>(out var bullet) || bullet.hasHitTarget
			|| bullet.torchWood == gameObject || bullet.isZombieBullet
			|| (bullet.theMovingWay != BulletMoveWay.MoveRight_threePeater && bullet.theBulletRow != thePlantRow))
			return;

		if (bullet.theBulletType == (int)CreateBullet.BulletType.Bullet_pea
			|| bullet.theBulletType == (int)CreateBullet.BulletType.Bullet_potato)
			board.OrangeFirePea(bullet, this);
	}
}
