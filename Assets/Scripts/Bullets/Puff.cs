using UnityEngine;

public class Puff : Bullet
{
	protected override void HitZombie(GameObject zombie)
	{
		Zombie component = zombie.GetComponent<Zombie>();
		component.TakeSourcedDamage(DamageType.Normal, theBulletDamage, fromType);
		ParticleManager.Instance?.SetParticle(17, base.transform.position, theBulletRow);
		PlaySound(component);
		Die();
	}
}
