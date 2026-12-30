using UnityEngine;

public class CornCabbage : Cornpult
{
    protected override int GetBulletType()
    {
        return (int)CreateBullet.BulletType.Bullet_bigKernal;
    }

    protected override int GetBulletType2()
    {
        return (int)CreateBullet.BulletType.Bullet_bigButter;
    }

    protected override int GetButterDamage()
    {
        return 60;
    }

    public override void OnCreate(int theColumn, int theRow)
    {
        PotEffects.CabbagePotEffect(this);
        PotEffects.CornPotEffect(this);
    }

    public override void OnMove(int originalColumn, int originalRow, int newColumn, int newRow)
    {
        if (board != null)
        {
            PotEffects.CabbagePotEffect(this);
            PotEffects.CornPotEffect(this);
        }
        Recover(20);
    }
}
