using UnityEngine;

public class ThreePeater : Shooter
{
	// Fusions nest the middle head differently, so the muzzle may sit under an extra art node.
	private Vector3 MuzzlePosition => Port41BulletHelper.GetShootOrigin(transform, transform.Find("headPos2/Shoot"), new Vector3(0.45f, 0.7f));

	protected override Bullet Shoot1()
	{
		if (board == null || CreateBullet.Instance == null) return null;
		Vector3 position = MuzzlePosition;
		float num = position.x + 0.1f;
		float y = position.y;
		int num2 = thePlantRow;
		GameObject obj = CreateBullet.Instance.SetBullet(num, y, num2, GetBulletType(), BulletMoveWay.MoveRight);
		ApplyShotDamage(obj);
		GameAPP.PlaySound(Random.Range(3, 5));
		if (board.roadNum <= 1)
		{
			Invoke(nameof(ExtraBullet), 0.2f);
			return obj != null ? obj.GetComponent<Bullet>() : null;
		}
		if (thePlantRow == 0)
		{
			ShootLower(num, y, num2 + 1);
			Invoke(nameof(ExtraBullet), 0.2f);
			return obj != null ? obj.GetComponent<Bullet>() : null;
		}
		if (thePlantRow == board.roadNum - 1)
		{
			ShootUpper(num, y, num2 - 1);
			Invoke(nameof(ExtraBullet), 0.2f);
			return obj != null ? obj.GetComponent<Bullet>() : null;
		}
		ShootLower(num, y, num2 + 1);
		ShootUpper(num, y, num2 - 1);
		return obj != null ? obj.GetComponent<Bullet>() : null;
	}

	private void ShootUpper(float X, float Y, int row)
	{
		ApplyShotDamage(CreateBullet.Instance.SetBullet(X, Y, row, GetBulletType(), BulletMoveWay.MoveRight_threePeater));
	}

	private void ShootLower(float X, float Y, int row)
	{
		ApplyShotDamage(CreateBullet.Instance.SetBullet(X, Y, row, GetBulletType(), BulletMoveWay.MoveRight_threePeater));
	}

	private void ExtraBullet()
	{
		Vector3 position = MuzzlePosition;
		float theX = position.x + 0.1f;
		float y = position.y;
		int theRow = thePlantRow;
		if (board != null && thePlantHealth > 0 && CreateBullet.Instance != null)
			ApplyShotDamage(CreateBullet.Instance.SetBullet(theX, y, theRow, GetBulletType(), 0));
	}

	private void ApplyShotDamage(GameObject shot)
	{
		if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
		{
			bullet.Damage = attackDamage;
			bullet.fromType = (MixData.PlantType)thePlantType;
		}
	}

	protected override GameObject SearchZombie()
	{
		if (board == null || board.zombieArray == null) return null;
		float entrance = IOSDisplayAdapter.UsesLetterbox
			? Mathf.Max(9.2f, CreateZombie.GetDefaultEntranceX(board) + 0.05f) : 9.2f;
		float origin = shadow != null ? shadow.transform.position.x : transform.position.x;
		foreach (GameObject item in board.zombieArray)
		{
			if (item == null || !item.TryGetComponent<Zombie>(out var target)
				|| Mathf.Abs(target.theZombieRow - thePlantRow) > 1) continue;
			float targetX = target.shadow != null ? target.shadow.transform.position.x : target.transform.position.x;
			if (targetX < entrance && targetX > origin && SearchUniqueZombie(target))
				return item;
		}
		return null;
	}
}
