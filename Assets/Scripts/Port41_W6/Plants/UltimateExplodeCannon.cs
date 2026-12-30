using UnityEngine;

public class UltimateExplodeCannon : CobCannon
{
    protected override void AnimShoot() => LaunchVariantShot(166);

    // "力量会给予希望": the Glove gives an Ultimate Fire Emperor Nut to a loaded cannon, and every
    // loaded cannon fires into the sky together. The nut stays where it was.
    internal static UltimateExplodeCannon SynergyTarget(GameObject held, int column, int row)
    {
        if (held == null || !held.TryGetComponent<UltimateJalaNut>(out _)
            || !Lawnf.TravelAdvanced(AdvBuff.力量会给予希望))
            return null;
        foreach (var plant in Lawnf.Get1x1Plants(column, row))
            if (plant is UltimateExplodeCannon cannon && cannon.avaliable)
                return cannon;
        return null;
    }

    public void ReadySuperShoot()
    {
        foreach (var plant in Lawnf.GetPlants(thePlantType, board, alloc: true))
        {
            if (plant is UltimateExplodeCannon cannon && cannon.avaliable)
                cannon.SuperShoot();
        }
    }

    private void SuperShoot()
    {
        this.SetAttributeCountdown(1f);
        avaliable = false;
        anim.SetTrigger("shoot2");
    }

    private void AnimShoot2()
    {
        Vector3 muzzle = transform.GetChild(0).position;
        var go = CreateBullet.Instance.SetBullet(muzzle.x, muzzle.y + .24f, thePlantRow, (int)CreateBullet.BulletType.Bullet_cannon_jalaNut, BulletMoveWay.Cannon);
        if (go != null && go.TryGetComponent<Bullet>(out var shot))
        {
            shot.Damage = attackDamage;
            shot.fromType = (MixData.PlantType)thePlantType;
        }
    }
}
