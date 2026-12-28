using UnityEngine;

public class Pea : Bullet
{
	protected override void HitZombie(GameObject zombie)
	{
		if (isHot)
		{
			FireZombie(zombie);
			return;
		}
		Zombie component = zombie.GetComponent<Zombie>();
		// Rear-firing shots slip past screen doors.
		component.TakeSourcedDamage(theMovingWay == (int)BulletMoveWay.Split_left ? DamageType.Shieldless : DamageType.Normal,
			theBulletDamage, fromType);
		ParticleManager.Instance?.SetParticle(0, base.transform.position, theBulletRow);
		PlaySound(component);
		Die();
	}

	protected override void HitPlant(GameObject plant)
	{
		Plant component = plant.GetComponent<Plant>();
		component.TakeDamage(theBulletDamage);
		ParticleManager.Instance?.SetParticle(0, base.transform.position, theBulletRow);
		GameAPP.PlaySound(Random.Range(0, 3));
		component.FlashOnce();
		Die();
	}
}
