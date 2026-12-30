using System.Collections.Generic;
using UnityEngine;

public class StarNut : WallNut
{
    protected override void Awake()
    {
        base.Awake();
        isNut = true;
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
    }

    private const int StarBullet = (int)CreateBullet.BulletType.Bullet_star;
    private const float MinVolleyInterval = 0.1f;
    private static readonly Vector2[] VolleyDirections =
    {
        Vector2.up, Vector2.down, Vector2.left, new Vector2(0.866f, 0.5f), new Vector2(0.866f, -0.5f)
    };
    private float nextVolleyTime;

    // Each bite releases five stars. The interval stops per-frame damage from flooding the lawn.
    public override void TakeDamage(int damage)
    {
        if (damage > 0 && board != null && GameAPP.theGameStatus == 0 && Time.time >= nextVolleyTime)
        {
            nextVolleyTime = Time.time + MinVolleyInterval;
            FireStars();
        }
        base.TakeDamage(damage);
    }

    private void FireStars()
    {
        Vector3 origin = TryGetComponent<Collider2D>(out var body) ? body.bounds.center : transform.position;
        int dmg = attackDamage > 0 ? attackDamage : 20;
        foreach (Vector2 direction in VolleyDirections)
        {
            GameObject shot = Port41BulletHelper.SpawnDirectionalBullet(origin.x, origin.y, thePlantRow, direction, StarBullet, dmg, 7f);
            if (shot != null && shot.TryGetComponent<Bullet>(out var bullet))
            {
                bullet.fromType = (MixData.PlantType)thePlantType;
                bullet.parentPlant = gameObject;
            }
        }
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
    }

    protected virtual void SetBullet(Transform _transform, BulletMoveWay theMovingWay)
    {
        if (board == null || _transform == null) return;
        int dmg = Port41ContentBootstrap.GetPlantAttackDamage(this, 40);
        GameObject go = Port41BulletHelper.SpawnBullet(_transform.position.x, _transform.position.y, thePlantRow, (int)CreateBullet.BulletType.Bullet_fireKelp, theMovingWay, dmg);
        if (go != null && go.TryGetComponent<Bullet>(out var b))
            b.transform.rotation = _transform.rotation;
    }
}
