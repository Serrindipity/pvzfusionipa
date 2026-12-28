using UnityEngine;

public class SnowPea : Pea
{
	protected override void HitZombie(GameObject zombie)
	{
		Zombie component = zombie.GetComponent<Zombie>();
		component.AddfreezeLevel(10);
		if (AdvantureData.GetResult(17, 2) && Random.Range(0, 12) == 0)
		{
			component.SetFreeze(2f);
		}
		int dmg = component.freezeSpeed == 0f ? theBulletDamage * 4 : theBulletDamage;
		DamageType dmgType = theMovingWay == (int)BulletMoveWay.Split_left ? DamageType.IceShieldless : DamageType.Ice;
		component.TakeSourcedDamage(dmgType, dmg, fromType);
		ParticleManager.Instance?.SetParticle(24, base.transform.position, theBulletRow);
		PlaySound(component);
		Die();
	}
}
