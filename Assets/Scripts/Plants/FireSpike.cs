using UnityEngine;

public class FireSpike : Plant
{
	private int conversions;

	protected override void Update()
	{
		base.Update();
		if (GameAPP.theGameStatus == 0 && this.IsPlantActive() && board != null && shadow != null)
			FireUpdate();
	}

	private void OnTriggerEnter2D(Collider2D collision)
	{
		if (GameAPP.theGameStatus != 0 || !this.IsPlantActive() || board == null
			|| !collision.TryGetComponent<Bullet>(out var bullet) || bullet.torchWood == gameObject
			|| bullet.hasHitTarget || bullet.isZombieBullet
			|| (bullet.theMovingWay != BulletMoveWay.Free && bullet.theBulletRow != thePlantRow)) return;

		bool converted;
		switch (bullet.theBulletType)
		{
			case 2: converted = JalaTorch.ConvertBullet(bullet, this, 232, bullet.theBulletDamage); break;
			case 10: converted = JalaTorch.ConvertBullet(bullet, this, 50, 20); break;
			default: return;
		}
		if (!converted || ++conversions <= 100) return;
		conversions = 0;
		for (int column = thePlantColumn + 1; column < board.columnNum; column++)
		{
			var plant = board.createPlant.SetPlant(column, thePlantRow, (int)MixData.PlantType.FireCaltrop);
			if (plant == null) continue;
			ParticleManager.Instance?.SetParticle(ParticleType.RandomCloud, plant.transform.position, thePlantRow);
			break;
		}
	}

	private void FireUpdate()
	{
		if (thePlantAttackCountDown > 0f)
		{
			UpdateAttackCountDown(Time.deltaTime);
			if (thePlantAttackCountDown <= 0f)
			{
				SummonFire();
				thePlantAttackCountDown = thePlantAttackInterval;
			}
		}
	}

	private void SummonFire()
	{
		Collider2D[] array = Physics2D.OverlapBoxAll(shadow.transform.position, new Vector2(1f, 1f), 0f);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].TryGetComponent<Zombie>(out var component) && component.board == board && component.theZombieRow == thePlantRow && !component.isMindControlled
				&& component.theStatus != 1 && !component.IsAwaitingVisibleEntrance)
			{
				GameAPP.PlaySound(Random.Range(59, 61));
				int theZombieType = component.theZombieType;
				if ((theZombieType == (int)ZombieType.DriverZombie || theZombieType == (int)ZombieType.SuperDriver || theZombieType == (int)ZombieType.JacksonDriver) && component is DriverZombie driver)
				{
					driver.KillByCaltrop();
					thePlantHealth = 0;
					return;
				}
				else
				{
					component.TakeSourcedDamage(DamageType.NormalAll, attackDamage, (MixData.PlantType)thePlantType);
					component.Warm();
				}
			}
		}
	}
}
