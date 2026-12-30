using UnityEngine;
using System.Collections.Generic;

public enum BigStarType
{
    Default = 0,
    SuperStar = 1,
    UltimateStar = 2,
    IronStar = 3,
    PickaxeStar = 4,
    SolarStar = 5,
    DoomStar = 6,
}

public class BigStar : MonoBehaviour
{
    public int type;

    public bool zombie;
    public int baseDamage;
    public int? bulletDamage;
    public int skinType;
    public float speedMutiplier;
    public MixData.PlantType fromType = (MixData.PlantType)(-1);

    private Board billiardBoard;
    private Vector2 billiardVelocity;
    private float billiardImpactY;
    private bool impactResolved;

    internal void BeginBilliardPurchase(Board lawn)
    {
        billiardBoard = lawn;
        billiardVelocity = new Vector2(7f, 0f);
        billiardImpactY = Lawnf.GetBoxYFromRow(lawn.roadNum / 2) + 0.5f;
    }

    protected virtual void Start()
    {
        var a = GetComponent<Animator>(); if (a != null) a.enabled = true;
        if (type == 6 && Board.Instance != null)
        {
            billiardBoard = Board.Instance;
            billiardVelocity = new Vector2(7f, 0f);
            int middle = billiardBoard.roadNum / 2;
            billiardImpactY = Lawnf.GetBoxYFromRow(middle) + 0.5f;
            if (billiardBoard.roadNum % 2 == 0)
                billiardImpactY = (billiardImpactY + Lawnf.GetBoxYFromRow(middle - 1) + 0.5f) * 0.5f;
        }
        GameAPP.PlaySound(95, 1f, 1f);
        Transform child = transform.Find("Sprite");
        if (child != null)
            child.gameObject.SetActive(GameAPP.config == null || !GameAPP.config.disableSolarStarEffect);
    }
    public virtual void Crash()
    {
        if (impactResolved) return;
        impactResolved = true;
        int dmg = baseDamage > 0 ? baseDamage : 1800;
        // Perk 1017: more damage for each Starfruit Emperor and Ultimate Clover on the lawn.
        if (Lawnf.TravelAdvanced(1017))
            dmg += 300 * (Lawnf.GetPlantCount((int)MixData.PlantType.UltimateStar, Board.Instance)
                + Lawnf.GetPlantCount(920, Board.Instance));
        bool underSun = Solar.Instance != null;     // the Sun doubles meteors and makes them drop sun
        if (underSun) dmg *= 2;
        float radius = type == (int)BigStarType.SuperStar ? 7f
            : type == (int)BigStarType.UltimateStar ? 11f : 5f;
        Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, radius, LayerMask.GetMask("Zombie"));
        var hitZombies = new HashSet<Zombie>();
        foreach (var col in cols)
        {
            if (!BulletHitFilter.TryResolveZombie(col, out var z) || z.theStatus == 1 ||
                z.isMindControlled || !hitZombies.Add(z)) continue;
            if (billiardBoard != null)
            {
                if (z.board == billiardBoard) z.TakeSourcedDamage(DamageType.Explode, dmg, fromType);
            }
            else z.TakeDamage(0, dmg);
        }
        if (underSun && CreateItem.Instance != null)
            for (int i = 0; i < 10; i++)
                CreateItem.Instance.SetCoin(0, 0, (int)ItemType.NormalSun, 0,
                    transform.position + (Vector3)(Random.insideUnitCircle * 2f));
        GameAPP.PlaySound(41, 1f, 1f);
        if (GameAPP.config == null || !GameAPP.config.disableSolarStarEffect)
        {
            CreateParticle.SetParticle(27, transform.position, 2);
            ParticleManager.Instance?.SetParticle(49, transform.position, 2);
            ParticleManager.Instance?.SetParticle(51, transform.position, 2);
            ScreenShake.TriggerShake();
        }
        if (type == (int)BigStarType.DoomStar)
        {
            if (GameAPP.config == null || !GameAPP.config.disableSolarStarEffect)
                CreateParticle.SetParticle(27, transform.position, 2);
            for (int ring = 1; ring <= 5; ring++)
                for (int degrees = 0; degrees < 360; degrees += 10)
                {
                    float angle = degrees * Mathf.Deg2Rad;
                    var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                    Vector2 position = (Vector2)transform.position + direction * (0.5f * ring);
                    var shot = Port41BulletHelper.SpawnDirectionalBullet(position.x, position.y, 2,
                        direction, (int)CreateBullet.BulletType.Bullet_seaStar, 20, 6f, true);
                    if (shot != null && shot.TryGetComponent(out Bullet bullet)) bullet.fromType = fromType;
                }
        }
        else if (Board.Instance != null)
            Board.Instance.StartCoroutine(Split(transform.position, StarBulletType(), bulletDamage ?? -1, fromType,
                speedMutiplier));
        Destroy(gameObject);
    }

    private const int StarsPerSplit = 180;

    private int StarBulletType() =>
        type == (int)BigStarType.SuperStar ? 48 : type == (int)BigStarType.UltimateStar ? 49 : 39;

    // Spread over a few frames: creating them all at once stalls the game.
    // Static and run by the board, because the meteor is destroyed on impact.
    private static System.Collections.IEnumerator Split(Vector2 origin, int bulletType, int damage,
        MixData.PlantType source, float speedMultiplier)
    {
        const int PerFrame = 30;
        bool lumos = bulletType == (int)CreateBullet.BulletType.Bullet_superStar, emperor = bulletType == (int)CreateBullet.BulletType.Bullet_ultimateStar;
        int row = Mathf.Clamp(Lawnf.GetRowFromY(origin.x, origin.y), 0, 5);
        for (int i = 0; i < StarsPerSplit; i++)
        {
            if (i > 0 && i % PerFrame == 0) yield return null;
            float angle = i * 2f * Mathf.PI / StarsPerSplit;
            var direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            // Homing stars steer themselves; plain ones fly straight out.
            var go = lumos || emperor
                ? Port41BulletHelper.SpawnBullet(origin.x, origin.y, row, bulletType, BulletMoveWay.External, damage)
                : Port41BulletHelper.SpawnDirectionalBullet(origin.x, origin.y, row, direction, bulletType,
                    damage, speedMultiplier > 0f ? 6f * speedMultiplier : 6f);
            if (go == null || !go.TryGetComponent<Bullet>(out var star)) continue;
            star.fromType = source;
            star.FreeAim = true;
            if (lumos && star is Bullet_superStar lumosStar)
                lumosStar.BeginLanternShot(direction, false, BulletStatus.Lanternstar_advanced);
        }
    }

    public virtual void ZombieCrash()
    {
        if (impactResolved) return;
        impactResolved = true;
        CreateParticle.SetParticle(49, transform.position, 2);
        GameAPP.PlaySound(41, 1f, 1f);
        ScreenShake.TriggerShake();
        Board owner = GetComponentInParent<Board>();
        if (owner == null) owner = Board.Instance;
        Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, 5f);
        var hitPlants = new HashSet<Plant>();
        foreach (var col in cols)
        {
            Plant plant = col != null ? col.GetComponentInParent<Plant>() : null;
            if (plant != null && plant.board == owner && plant.thePlantHealth > 0 && hitPlants.Add(plant))
                plant.TakeDamage(Mathf.Max(200, baseDamage));
        }
        CreateStars(2);    // a zombie meteor bursts into a few stars
        Destroy(gameObject);
    }

    public virtual void CreateStars(int bulletType)
    {
        if (Board.Instance == null || CreateBullet.Instance == null || GameAPP.theGameStatus != 0) return;
        int dmg = bulletDamage ?? (baseDamage > 0 ? baseDamage : 120);
        Vector2[] dirs = { Vector2.right, Vector2.up, Vector2.left, Vector2.down, new Vector2(1f, 1f).normalized, new Vector2(-1f, 1f).normalized };
        foreach (var d in dirs)
        {
            var go = Port41BulletHelper.SpawnDirectionalBullet(transform.position.x, transform.position.y, Mathf.Clamp(0, 0, 5), d, bulletType, dmg, 6f, true);
            if (go != null && go.TryGetComponent<Bullet>(out var b))
            {
                b.isZombieBullet = zombie;
                b.fromType = fromType;
            }
        }
    }

    public virtual void SetStar(int bigStarType)
    {
        type = bigStarType;
        Start();
    }

    protected virtual void Update()
    {
        if (impactResolved || GameAPP.theGameStatus != 0) return;
        if (billiardBoard != null)
        {
            float deltaTime = Time.deltaTime;
            billiardVelocity.y -= 9.8f * deltaTime;
            transform.position += (Vector3)(billiardVelocity * deltaTime);
            transform.Rotate(0f, 0f, -180f * deltaTime);
            if (transform.position.y < billiardImpactY) Crash();
            return;
        }
        float mult = speedMutiplier > 0f ? speedMutiplier : 1f;
        transform.position += Vector3.down * (3.2f * mult * Time.deltaTime);
        transform.Rotate(0f, 0f, -180f * Time.deltaTime);
        float targetY = Mouse.Instance != null ? Mouse.Instance.GetBoxYFromRow(2) : 0f;
        if (transform.position.y <= targetY)
        {
            if (zombie) ZombieCrash();
            else Crash();
        }
    }
}
