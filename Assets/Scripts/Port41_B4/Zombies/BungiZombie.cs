using UnityEngine;
using UnityEngine.Rendering;

public class BungiZombie : Zombie
{
    public GameObject BungeeCord;
    public GameObject bungeeTarget;
    public int targetColumn;
    public SpriteRenderer s;
    public bool setZombie;
    public ZombieType theSetZombieType;

    public void SetZombie()
    {
        setZombie = true;
        theSetZombieType = Lawnf.GetRandomBungiType();
    }

    private const int Descending = 23;
    private const int Ascending = 24;
    private bool _bossPayload;
    private bool izTargetSet;
    private IZECard placementCard;
    private float _groundY;
    private bool _finished;

    internal void SetBossTarget(ZombieBoss source, int column)
    {
        _bossPayload = true;
        setZombie = false;
        targetColumn = column;
        var targets = Lawnf.GetAllPlants(source.board);
        targets.RemoveAll(p => p == null || p.thePlantHealth <= 0 || p.thePlantColumn != column);
        theZombieRow = targets.Count == 0 ? Random.Range(0, source.board.roadNum)
            : targets[Random.Range(0, targets.Count)].thePlantRow;
    }

    protected override void Awake()
    {
        base.Awake();
        theStatus = TypeMgr.AirborneZombieStatus;
        var mouse = Mouse.Instance;
        var lawn = GetComponentInParent<Board>();
        if (lawn != null && (lawn.isIZ || lawn.boardTag.isIZ) && mouse != null
            && mouse.theIZECardOnMouse != null && mouse.theZombieTypeOnMouse is 45 or 63)
        {
            placementCard = mouse.theIZECardOnMouse;
            placementCard.onSetZombie += OnPlacedByCard;
        }
    }

    private void OnPlacedByCard(Zombie placed)
    {
        if (placed != this || Mouse.Instance == null) return;
        SetIZTarget(Mouse.Instance.theMouseColumn, Mouse.Instance.theMouseRow);
        ReleasePlacementCard();
    }

    internal void SetIZTarget(int column, int row)
    {
        if (board == null || column < 0 || column >= board.columnNum || row < 0 || row >= board.roadNum) return;
        izTargetSet = true;
        targetColumn = column;
        theZombieRow = row;
    }

    private void ReleasePlacementCard()
    {
        if (placementCard != null) placementCard.onSetZombie -= OnPlacedByCard;
        placementCard = null;
    }

    private void OnDestroy() => ReleasePlacementCard();

    public override void Tick(float dt)
    {
        base.Tick(dt);
        if (GameAPP.theGameStatus != 0 || theStatus == 1) return;
        UpdateDescent(dt);
    }

    private void UpdateDescent(float dt)
    {
        var position = transform.position;
        if (theStatus == Descending && !_finished)
        {
            position.y = Mathf.MoveTowards(position.y, _groundY + 0.5f, 10.8f * dt);
            transform.position = position;
            if (!_bossPayload) BungeeTargetPositonUpdate();
            if (position.y > _groundY + 0.5f) return;
            if (FindUmbrella()) return;

            _finished = true;
            if (anim != null) anim.SetTrigger("steal");
            if (izTargetSet || anim == null) AnimCatch();
        }
        else if (theStatus == Ascending)
        {
            transform.position += Vector3.up * (15.6f * dt);
            if (transform.position.y > 10f) Die(2);
        }
    }

    public void Blocked()
    {
        if (setZombie && CreateZombie.Instance != null)
        {
            CreateZombie.Instance.SetZombie(0, theZombieRow, (int)theSetZombieType, transform.position.x, false);
        }
        Die(2);
    }

    public void AnimCatch()
    {
        if (theStatus != Descending || !_finished) return;
        if (setZombie) AnimPutZombie();
        else
        {
            var victims = Lawnf.Get1x1Plants(targetColumn, theZombieRow);
            victims.RemoveAll(p => !Stealable(p) || p.thePlantHealth <= 0);
            if (victims.Count > 0)
            {
                victims[Random.Range(0, victims.Count)].Die(5);
                GameAPP.PlaySound(62, 0.5f, 1f);
            }
        }
        if (TryGetComponent<Collider2D>(out var collider)) collider.enabled = false;
        bungeeTarget?.SetActive(false);
        theStatus = Ascending;
    }

    public virtual void Scream()
    {
        if (this == null) return;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        GameAPP.PlaySound(Random.Range(8, 10), 0.5f, 1f);
    }

    public override long GetDamage(long theDamage, DamageType theDamageType, bool fix = false, MixData.PlantType fromType = (MixData.PlantType)(-1))
    {
        if (Lawnf.TravelDebuff(20)) theDamage = (long)(theDamage * 0.7f);
        return base.GetDamage(theDamage, theDamageType, fix, fromType);
    }

    public virtual bool Stealable(Plant plant)
    {
        if (this == null) return default;
        if (theZombieRow < 0) theZombieRow = 0;
        theZombieAttackCountDown = Mathf.Max(0f, theZombieAttackCountDown);
        if (theStatus != 1 && Board.Instance != null) theButterCountDown = Mathf.Max(0f, theButterCountDown);
        return plant != null && !TypeMgr.IsCaltrop((MixData.PlantType)plant.thePlantType);
    }

    /// <summary>Lets an umbrella in the 3x3 around the target turn the bungee away.</summary>
    public virtual bool FindUmbrella()
    {
        foreach (var nearby in Lawnf.Get3x3Plants(targetColumn, theZombieRow))
        {
            if (nearby == null || nearby.thePlantHealth <= 0) continue;
            if (nearby is BloverUmbrella blover && nearby.thePlantColumn == targetColumn && nearby.thePlantRow == theZombieRow)
            {
                GameAPP.PlaySound(106, 0.5f, 1f);
                blover.BlockBungi(this);
                return true;
            }
            if (nearby is Umbrellaleaf umbrella && umbrella.thePlantSpeed > 0f)
            {
                umbrella.Block();
                Blocked();
                return true;
            }
        }
        return false;
    }

    public virtual void SetTarget()
    {
        var plants = Lawnf.GetAllPlants(board);
        var stealable = new System.Collections.Generic.List<Plant>();
        foreach (var p in plants) if (Stealable(p)) stealable.Add(p);
        if (stealable.Count > 0)
        {
            var picked = stealable[Random.Range(0, stealable.Count)];
            targetColumn = picked.thePlantColumn;
            theZombieRow = picked.thePlantRow;
        }
        else
        {
            GetZombiePlace();
        }
    }

    public virtual void GetZombiePlace()
    {
        targetColumn = Random.Range(3, 8);
        theZombieRow = Random.Range(0, Mathf.Max(1, board != null ? board.roadNum : 5));
    }

    public virtual void BungeeTargetPositonUpdate()
    {
        if (bungeeTarget == null) return;
        float x = Lawnf.GetBoxXFromColumn(targetColumn);
        float y = board?.SceneLayout?.HeightAtX(theZombieRow, x)
            ?? Lawnf.GetZombieY(x, theZombieRow);
        bungeeTarget.transform.position = new Vector3(x, y, bungeeTarget.transform.position.z);
    }

    public virtual void AnimPutZombie()
    {
        if (setZombie && CreateZombie.Instance != null)
        {
            var go = CreateZombie.Instance.SetZombie(theZombieRow, (int)theSetZombieType, transform.position.x, false);
            if (go != null && go.TryGetComponent<Zombie>(out var nz) && board != null)
                board.SetHealthInTravel(nz);
        }
    }

    protected override void Start()
    {
        base.Start();
        ReleasePlacementCard();
        Scream();
        if (!_bossPayload && !izTargetSet)
        {
            if (setZombie) GetZombiePlace();
            else SetTarget();
        }
        theStatus = Descending;
        float x = Lawnf.GetBoxXFromColumn(targetColumn);
        _groundY = board?.SceneLayout?.HeightAtX(theZombieRow, x)
            ?? (Mouse.Instance != null ? Mouse.Instance.GetLandY(x, theZombieRow) : Lawnf.GetBoxYFromRow(theZombieRow));
        transform.position = new Vector3(x, 10f, transform.position.z);
        bungeeTarget?.SetActive(!_bossPayload);
        if (!_bossPayload) BungeeTargetPositonUpdate();
        UnitVisualEffectBridge.GetOrAdd(gameObject).SetSortingLayerAndOrder($"zombie{board?.VisualRow(theZombieRow) ?? theZombieRow}", 200);
    }
}
