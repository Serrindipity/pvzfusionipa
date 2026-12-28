using System.Collections.Generic;
using UnityEngine;

public class StarPuff : StarFruit
{
    protected override void Awake()
    {
        base.Awake();
        Transform sh = transform.Find("Shoot");
        if (sh == null) sh = transform.Find("shoot");
        if (sh == null && transform.Find("Shadow") == null)
        {
            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
        }
    }

    protected override void Start()
    {
        base.Start();
        if (thePlantAttackInterval <= 0f) thePlantAttackInterval = 1.4f;
    }

    protected override int GetBulletType() => 30;

    protected override GameObject SetBullet(Vector3 origin, Vector2 direction, int bulletType, int damage)
        => base.SetBullet(origin, direction, bulletType, Port41ContentBootstrap.GetPlantAttackDamage(this, 20));
}
