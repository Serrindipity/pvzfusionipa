using UnityEngine;

public class LittleCabbageSquash : MonoBehaviour
{
    public int row;
    public int attackDamage;
    public Board board;
    public Transform shoot;
    public Transform center;
    public int small;
    public float x;
    public float y;
    public float dy;

    protected virtual void Start()
    {
        var a = GetComponent<Animator>(); if (a != null) a.enabled = true;
        if (board == null) board = Board.Instance;
        if (board != null && board.GetBoxType(Lawnf.GetColumnFromX(transform.position.x), row) == BoxType.Water)
        {
            Lawnf.SetWaterSplat(transform.position, row);
            GameAPP.PlaySound(75, 0.5f, 1f);
            Destroy(gameObject);
            return;
        }
        foreach (var c in Physics2D.OverlapCircleAll(transform.position, 1.5f))
        {
            if (c != null && c.TryGetComponent<Zombie>(out var z) && Lawnf.InLandStatus(z))
                z.TakeDamage(11, Mathf.Max(180, attackDamage));
        }
    }
    private const float ThrowSpread = 0.3f;
    private const float DefaultGravity = 9.81f;

    /// <summary>Throws the next squash cabbage forward at half damage; the chain ends off the lawn.</summary>
    public virtual void AnimShoot()
    {
        if (board == null) return;
        Vector3 pos = shoot != null ? shoot.position : transform.position;
        var go = Port41BulletHelper.SpawnBullet(pos.x, pos.y, row, (int)CreateBullet.BulletType.Bullet_squashCabbage,
            BulletMoveWay.External, Mathf.Max(1, attackDamage / 2));
        if (go != null && go.TryGetComponent<Bullet>(out var b))
        {
            if (b is Bullet_squashCabbage cabbage) cabbage.small = small + 1;
            var velocity = new Vector2(x + Random.Range(-ThrowSpread, ThrowSpread), y + Random.Range(-ThrowSpread, ThrowSpread));
            var fall = Vector2.down * (dy > 0f ? dy : DefaultGravity);
            go.AddComponent<Port41LobbedBulletMover>().InitFragmentFlight(b, velocity, fall);
        }
        GameAPP.PlaySound(Random.Range(3, 5), 0.5f, 1f);
    }
    public virtual void Die()
    {
        Destroy(gameObject);
    }
}
