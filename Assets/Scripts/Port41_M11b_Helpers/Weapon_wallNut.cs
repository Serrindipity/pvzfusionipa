using UnityEngine;

public class Weapon_wallNut : PlayerWeapon
{
    protected override void Shoot()
    {
        Vector3 pos = player != null && player.center != null ? player.center.position : transform.position;
        int col = Mouse.Instance != null ? Mouse.Instance.GetColumnFromX(pos.x) : 2;
        int row = Mouse.Instance != null ? Mouse.Instance.GetRowFromY(pos.x, pos.y) : 2;
        LoonManager.GetLoon(Board.Instance, col, row, (MixData.PlantType)931);
        if (CreatePlant.Instance != null)
        {
            GameObject spawned = CreatePlant.Instance.SetPlant(col, row, (int)MixData.PlantType.WallNut, null, default, isFreeSet: true);
            if (spawned != null && spawned.TryGetComponent<Plant>(out var p))
            {
                p.thePlantMaxHealth = Mathf.Max(p.thePlantMaxHealth, AttackDamage * 40);
                p.thePlantHealth = p.thePlantMaxHealth;
            }
        }
        GameAPP.PlaySound((int)SoundType.PlantGrow, 0.5f, 1.0f);
    }
}
