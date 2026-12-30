using UnityEngine;

public class Bullet_helmetPea : Bullet_ironPea
{
    protected override void HitZombie(GameObject contact)
    {
        if (contact == null || !contact.TryGetComponent<Zombie>(out var target) || !TryBeginImpact()) return;

        ScareFootballZombie(target);
        target.TakeSourcedDamage(DamageType.Normal, Damage, fromType);
        ParticleManager.Instance?.SetParticle(18, transform.position, target.theZombieRow);
        PlaySound(target);
        Die();
    }

    internal static void ScareFootballZombie(Zombie target)
    {
        switch (target.theZombieType)
        {
            case (int)ZombieType.FootballZombie:
            case (int)ZombieType.FlagFootball:
            case (int)ZombieType.PolFootballZombie:
            case (int)ZombieType.TallNutFootballZombie:
                target.Scared(2f);
                break;
        }
    }
}
