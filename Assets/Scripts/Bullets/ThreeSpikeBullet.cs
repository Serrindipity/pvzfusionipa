using UnityEngine;

public class ThreeSpikeBullet : Bullet
{
	protected override void CheckZombie(GameObject zombie)
	{
		if (zombie == null || !zombie.TryGetComponent<Zombie>(out var target)
			|| !Accepts(target, BulletHitFilter.ZombieRefusal(this, target)) || !TryRecordDistinctHit(zombie))
			return;

		HitZombie(zombie);
	}

	protected override void HitZombie(GameObject zombie)
	{
		if (zombie == null || !zombie.TryGetComponent<Zombie>(out var target)) return;
		target.TakeSourcedDamage(DamageType.Shieldless, 5, fromType);
		if (CanPunctureVehicle(target))
		{
			float vehicleFraction = AdvantureData.GetResult(30, 2) ? 0.6f : 0.3f;
			target.TakeSourcedDamage(DamageType.Shieldless, (int)(target.theMaxHealth * vehicleFraction), fromType);
			Die();
		}

		PlaySound(target);
	}

	private static bool CanPunctureVehicle(Zombie target) =>
		target is CatapultZombie || (target is DriverZombie || target is Driver_a)
			&& target.theZombieType != (int)ZombieType.UltimateJacksonDriver;

	public override void HitLand()
	{
		GameAPP.PlaySound(Random.Range(0, 3));
		Die();
	}
}
