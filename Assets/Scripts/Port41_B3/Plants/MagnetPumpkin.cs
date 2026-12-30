using System.Collections.Generic;
using UnityEngine;

public class MagnetPumpkin : Pumpkin
{
    protected override void Start()
    {
        base.Start();
        attributeCountdown = 6f;
    }

    public override void AttributeEvent()
    {
        if (board == null || !this.IsPlantActive() || GameAPP.theGameStatus != 0)
        {
            return;
        }
        attributeCountdown = 6f;
        int links = ThreeMagnetshroom.NetworkWeight(board, MagnetSystem.GetPlants(this));
        Vector2 origin = (Vector2)(shadow != null ? shadow.transform.position : transform.position) + Vector2.up * .2f;
        var hit = new HashSet<Zombie>();
        foreach (var contact in Physics2D.OverlapBoxAll(origin, new Vector2(3f, 3f), 0f, zombieLayer))
        {
            if (!BulletHitFilter.TryResolveZombie(contact, out var zombie) || zombie.board != board
                || !BulletHitFilter.CanHitGroundZombie(zombie) || Mathf.Abs(zombie.theZombieRow - thePlantRow) > 1
                || !IsMagneticTarget(zombie) || !hit.Add(zombie)) continue;

            int damage = (int)(20 * links * zombie.theSpeed);
            if (board.GetBoxType(zombie.Column, zombie.theZombieRow) == BoxType.Water)
                damage *= 2;
            zombie.TakeSourcedDamage(DamageType.Shieldless, damage, (MixData.PlantType)thePlantType);
        }
    }

    private static bool IsMagneticTarget(Zombie zombie) =>
        zombie.theFirstArmorType is 2 or 4 or 5 or 7 or 8
        || TypeMgr.HasMetalShield(zombie)
        || zombie is JackboxZombie or PogoZombie or MinerZombie
        || zombie.theZombieType is (int)ZombieType.SubmarineZombie or (int)ZombieType.DriverZombie or (int)ZombieType.SuperDriver or (int)ZombieType.IronGargantuar or (int)ZombieType.IronRedGargantuar or (int)ZombieType.MachineNutZombie or (int)ZombieType.IronPeaZombie or (int)ZombieType.SuperSubmarine or (int)ZombieType.JacksonDriver or (int)ZombieType.SuperMachineNutZombie
            or (int)ZombieType.UltimateMachineNutZombie or (int)ZombieType.UltimateKirovZombie or (int)ZombieType.UltimateJacksonDriver or (int)ZombieType.CherrySubmarine or >= 310 and <= 314 or >= 321 and <= 323 or 340;
}
