using System.Collections.Generic;
using UnityEngine;

public class IronGargantuar : Zombie
{
    protected float _portSmashCooldown;

    protected override void Awake()
    {
        base.Awake();
    }

    public override void Tick(float dt)
    {
        base.Tick(dt);
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        if (_portSmashCooldown > 0f) _portSmashCooldown -= dt;
    }

    public override void AddPoisonLevel()
    {
        RemoveBuff(4);
    }
    public override void Buttered(float time = 4f, bool sprite = true)
    {
        theButterCountDown = 0f;
    }
    public virtual void EatGarlic(Plant plant, float time = 1f, bool withSound = true)
    {
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
    }
    public virtual void Garliced(bool playSound = false, bool certainRow = false)
    {
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
    }
    public virtual void LoseIronHead()
    {
        if (GameAPP.theGameStatus != 0) return;
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>(true))
        {
            if (sr != null && sr.name.ToLowerInvariant().Contains("iron")) sr.enabled = false;
        }
    }
    public override void SetCold(float time) { }
    public override void SetFreeze(float time) { }
    public override void SetJalaed() { }
    public override void SetEmbered(bool ulti = false) { }
    public override void SetPoison(float time = 10f)
    {
        RemoveBuff(4);
    }


    protected override void BodyTakeDamage(int theDamage)
    {
        base.BodyTakeDamage(theDamage);
        float maxHp = Mathf.Max(1f, theMaxHealth);
        if (Lawnf.ValueBetween(theHealth, 0f, maxHp * 0.67f))
        {
            for (int i = 0; i < Mathf.Min(transform.childCount, 2); i++)
            {
                var c = transform.GetChild(i);
                if (c != null && c.TryGetComponent<Renderer>(out var r) && c.name.Contains("arm"))
                    r.enabled = false;
            }
        }
        if (Lawnf.ValueBetween(theHealth, 0f, maxHp * 0.33f))
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                var c = transform.GetChild(i);
                if (c != null && c.name.Contains("outer"))
                    c.gameObject.SetActive(false);
            }
        }
    }

    public override void DestoryZombie()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        GameAPP.PlaySound(43, 0.5f, 1f);
        Destroy(gameObject);
    }

    protected override void DieEvent()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        GameAPP.PlaySound(43, 0.5f, 1f);
        Lawnf.ZombieExplode(transform.position, 2f, 300, false, false);
    }

    // It rolls over plants as the vehicles do; it does not stop to eat them.
    public override bool CanAttack(IDamageable target) => false;

    protected override Plant CrashEntity(Collider2D collision, bool inWater = false, float knockBack = 1f)
        => CrashLandVehicle(collision, knockBack, () => { });

    protected override void OnTriggerStay2D(Collider2D collision)
    {
        if (board == null || GameAPP.theGameStatus != 0 || theStatus == 1 || beforeDying || collision == null) return;
        CrashEntity(collision);
    }

    // The vehicle rule passes over spike plants; the original has this one stamp on them.
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (isMindControlled || collision == null || !collision.TryGetComponent<Plant>(out var plant)
            || plant.thePlantRow != theZombieRow || !TypeMgr.IsCaltrop(plant.thePlantType)) return;
        plant.FlashOnce();
        plant.TakeDamage(150);
    }
}
