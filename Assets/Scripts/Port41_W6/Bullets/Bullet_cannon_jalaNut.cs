using System.Runtime.CompilerServices;
using UnityEngine;

public class Bullet_cannon_jalaNut : Bullet_cannon
{
    private sealed class ImpactBank
    {
        public int Count;
    }

    private const int DetonationCost = 8;
    private const int MeteorStrikes = 11;
    private const int MeteorDamageMultiplier = 80;
    private static readonly ConditionalWeakTable<Board, ImpactBank> ImpactBanks =
        new ConditionalWeakTable<Board, ImpactBank>();

    public GameObject prefab;

    // A sky shell is never aimed at a tile: it climbs out of view and is counted up there.
    protected override void Update()
    {
        if (GameAPP.theGameStatus != 0 || IsDestructionRequested) return;
        theExistTime += Time.deltaTime;
        transform.position += Vector3.up * (12f * Time.deltaTime);
        if (theExistTime >= 1f) HitLand();
    }

    // The base class removes shots that leave the board.
    protected override void FixedUpdate() { }

    protected override void OnTriggerEnter2D(Collider2D collision) { }

    protected override bool CannonEffect()
    {
        var board = Board.Instance;
        if (IsDestructionRequested || board == null) return true;

        var bank = ImpactBanks.GetValue(board, _ => new ImpactBank());
        if (++bank.Count < DetonationCost) return true;

        bank.Count -= DetonationCost;
        if (prefab == null || !prefab.TryGetComponent<NutItem>(out var effectPrefab)) return false;

        GameAPP.PlaySound(95, 0.5f, 1f);
        var effect = Instantiate(effectPrefab, transform.position, Quaternion.identity, board.transform);
        effect.board = board;
        effect.damage = (int)System.Math.Min(int.MaxValue, (long)MeteorDamageMultiplier * theBulletDamage);
        effect.strikes = MeteorStrikes;
        effect.fromType = (int)fromType;
        return true;
    }
}
