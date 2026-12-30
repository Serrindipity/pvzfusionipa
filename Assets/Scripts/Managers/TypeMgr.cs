using System.Collections.Generic;
using UnityEngine;

public partial class TypeMgr : MonoBehaviour
{
	public static readonly HashSet<int> ExtraFlyingZombieIds = new HashSet<int> { 25, 26, 29, 53 };
	public static readonly HashSet<int> ExtraVehicleZombieIds = new HashSet<int> { 16, 18, 31, 40 };
	/// <summary>A carried iron shield, which magnets take. Newspaper is not one.</summary>
	public static bool HasMetalShield(Zombie zombie) => (SecondArmorType)zombie.theSecondArmorType
		is SecondArmorType.Door or SecondArmorType.Ladder or SecondArmorType.RedLadder;

	// The original's Flying status. Submerged snorkels use 7 and are not airborne.
	internal const int AirborneZombieStatus = (int)ZombieStatus.Flying;

	[UnityEngine.Scripting.Preserve]
	public static bool IsAirborneZombie(Zombie z)
	{
		if (z == null || z.theStatus == 1 || z.theStatus == 3 || z.theStatus == 9)
			return false;

		// Zombonis are ground vehicles.
		if (z.theZombieType == (int)ZombieType.SnorkleZombie || z.theZombieType == (int)ZombieType.DriverZombie)
			return false;

		bool flying = z.theStatus == AirborneZombieStatus;
		// Balloon prefabs explicitly leave the flying state when their balloon bursts.
		if (z is BalloonZombie)
			return flying;

		return ExtraFlyingZombieIds.Contains(z.theZombieType) || flying
			|| TypeConfiguration.HasZombieCategory(z.theZombieType, ZombieCategory.IsAirZombie);
	}

	public static bool IsVehicleZombie(Zombie z)
	{
		return z != null && (ExtraVehicleZombieIds.Contains(z.theZombieType)
			|| TypeConfiguration.HasZombieCategory(z.theZombieType, ZombieCategory.IsDriverZombie));
	}

	public static bool IsPotatoMine(int theSeedType)
	{
		switch (theSeedType)
		{
		case (int)MixData.PlantType.PotatoMine:
		case (int)MixData.PlantType.PeaMine:
		case (int)MixData.PlantType.SunMine:
		case (int)MixData.PlantType.PotatoNut:
		case (int)MixData.PlantType.PotatoChomper:
			return true;
		default:
			return TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.PotatoPlants);
		}
	}

	public static bool IsNut(int theSeedType)
	{
		if (IsTallNut(theSeedType))
		{
			return true;
		}
		switch (theSeedType)
		{
		case (int)MixData.PlantType.WallNut:
		case (int)MixData.PlantType.BigWallNut:
		case (int)MixData.PlantType.UltimateChomper:
		case (int)MixData.PlantType.SuperSunNut:
		case (int)MixData.PlantType.CherryNut:
		case (int)MixData.PlantType.PeaNut:
		case (int)MixData.PlantType.SunNut:
		case (int)MixData.PlantType.PotatoNut:
		case (int)MixData.PlantType.NutChomper:
		case (int)MixData.PlantType.SuperChomper:
		case (int)MixData.PlantType.PuffNut:
		case (int)MixData.PlantType.IronNut:
			return true;
		default:
			return TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.WallNutPlants)
				|| TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.BigNutPlants)
				|| TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.PumpkinPlants);
		}
	}

	public static bool IsNut(MixData.PlantType theSeedType) => IsNut((int)theSeedType);

	public static bool IsPlantern(int theSeedType)
	{
		return TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.PlanternPlants);
	}

	public static bool IsPlantern(MixData.PlantType theSeedType) => IsPlantern((int)theSeedType);

	public static bool IsCaltrop(int theSeedType)
	{
		switch (theSeedType)
		{
		case (int)MixData.PlantType.Caltrop:
		case (int)MixData.PlantType.ObsidianSpike:
		case (int)MixData.PlantType.SpikeRock:
		case (int)MixData.PlantType.TorchSpike:
		case (int)MixData.PlantType.JalaCaltrop:
		case (int)MixData.PlantType.SquashSpike:
		case (int)MixData.PlantType.ThreeSpike:
		case (int)MixData.PlantType.IceSpikeRock:
		case (int)MixData.PlantType.FireSpikeRock:
			return true;
		default:
			return TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.CaltropPlants)
				|| TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.SpikeRockPlants);
		}
	}

	public static bool IsTallNut(int theSeedType)
	{
		switch (theSeedType)
		{
		case (int)MixData.PlantType.UltimateChomper:
		case (int)MixData.PlantType.TallNut:
		case (int)MixData.PlantType.TallNutFootball:
		case (int)MixData.PlantType.TallIceNut:
		case (int)MixData.PlantType.TallFireNut:
			return true;
		default:
			return TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.TallNutPlants);
		}
	}

	public static bool IsTangkelp(int theSeedType)
	{
		switch (theSeedType)
		{
		case (int)MixData.PlantType.Tanglekelp:
		case (int)MixData.PlantType.Jalakelp:
		case (int)MixData.PlantType.Squashkelp:
		case (int)MixData.PlantType.Threekelp:
		case (int)MixData.PlantType.KelpTorch:
		case (int)MixData.PlantType.SuperKelp:
			return true;
		default:
			return TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.KelpPlants);
		}
	}

	public static bool IsWaterPlant(int theSeedType)
	{
		return IsTangkelp(theSeedType) || IsLily(theSeedType)
			|| TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.WaterPlants);
	}

	public static bool IsWaterPlant(MixData.PlantType theSeedType) => IsWaterPlant((int)theSeedType);

	public static bool IsLily(int theSeedType) => theSeedType == (int)MixData.PlantType.LilyPad || TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.LilyPlants);
	public static bool IsLily(MixData.PlantType theSeedType) => IsLily((int)theSeedType);
	public static bool IsLily(Plant plant) => plant != null && (plant.isLily || IsLily(plant.thePlantType));
	public static bool IsPot(int theSeedType) => TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.PotPlants);
	public static bool IsPot(MixData.PlantType theSeedType) => IsPot((int)theSeedType);
	public static bool IsPot(Plant plant) => plant != null && (plant.isPot || IsPot(plant.thePlantType));
	public static HashSet<MixData.PlantType> RedPlant => new HashSet<MixData.PlantType>(System.Linq.Enumerable.Select(TypeConfiguration.GetPlants(PlantCategory.RedPlant), id => (MixData.PlantType)id));

	public static bool IsBossZombie(int zombieType) => TypeConfiguration.IsBossZombie(zombieType);
	public static bool IsBossZombie(ZombieType zombieType) => TypeConfiguration.IsBossZombie((int)zombieType);
	public static HashSet<ZombieType> LeaderZombies
	{
		get
		{
			var set = new HashSet<ZombieType>();
			foreach (int id in TypeConfiguration.GetZombies(ZombieCategory.LeaderZombies))
				set.Add((ZombieType)id);
			return set;
		}
	}
	public static bool IsPickaxeStar(int seedType) => seedType == (int)MixData.PlantType.PickaxeStar || TypeConfiguration.HasPlantCategory(seedType, PlantCategory.PickaxeStars);
	public static bool IsPickaxeStar(MixData.PlantType seedType) => IsPickaxeStar((int)seedType);
	public static bool IsGargantuar(int zombieType) => zombieType == (int)ZombieType.DollSilver || zombieType == (int)ZombieType.IronGargantuar
		|| IsBossZombie(zombieType) || TypeConfiguration.HasZombieCategory(zombieType, ZombieCategory.IsGargantuar);
	public static bool IsGargantuar(ZombieType zombieType) => IsGargantuar((int)zombieType);
	public static bool IsLeaderZombie(int zombieType) => TypeConfiguration.HasZombieCategory(zombieType, ZombieCategory.LeaderZombies);
	public static bool IsLeaderZombie(ZombieType zombieType) => IsLeaderZombie((int)zombieType);
	public static bool UltimateZombie(int zombieType) => TypeConfiguration.HasZombieType(zombieType)
		? TypeConfiguration.HasZombieCategory(zombieType, ZombieCategory.UltimateZombie)
		: zombieType >= 200;
	public static bool UltimateZombie(ZombieType zombieType) => TypeConfiguration.HasZombieCategory((int)zombieType, ZombieCategory.UltimateZombie);
	public static bool BannedInRandomZombies(ZombieType zombieType)
	{
		int id = (int)zombieType;
		if (TypeConfiguration.HasZombieCategory(id, ZombieCategory.IsAirZombie)) return true;
		var board = Board.Instance;
		if (board == null) return false;
		return IsBossZombie(id) || TypeConfiguration.HasZombieCategory(id, ZombieCategory.BannedInRandomZombies)
			|| (TypeConfiguration.HasZombieCategory(id, ZombieCategory.SnowMapOnly) && !MapData_cs.SnowMaps.Contains(board.sceneType));
	}
	public static bool UltiZombie_level(ZombieType zombieType) => TypeConfiguration.HasZombieCategory((int)zombieType, ZombieCategory.UltiZombie_level_a)
		|| TypeConfiguration.HasZombieCategory((int)zombieType, ZombieCategory.UltiZombie_level_b)
		|| TypeConfiguration.HasZombieCategory((int)zombieType, ZombieCategory.UltiZombie_level_c);
	public static bool WaterZombie(ZombieType zombieType) => TypeConfiguration.HasZombieCategory((int)zombieType, ZombieCategory.WaterZombie);
	public static bool IsAirZombie(ZombieType zombieType) => ExtraFlyingZombieIds.Contains((int)zombieType) || TypeConfiguration.HasZombieCategory((int)zombieType, ZombieCategory.IsAirZombie);
	public static bool IsDriverZombie(ZombieType zombieType) => ExtraVehicleZombieIds.Contains((int)zombieType) || TypeConfiguration.HasZombieCategory((int)zombieType, ZombieCategory.IsDriverZombie);
	public static Dictionary<int, int> AmphibiousZombieToWater => TypeConfiguration.ToWater;
	public static Dictionary<int, int> AmphibiousZombieToLand => TypeConfiguration.ToLand;

    public static bool IsBigZombie(ZombieType type) => IsGargantuar(type)
        || TypeConfiguration.HasZombieCategory((int)type, ZombieCategory.IsDriverZombie)
        || TypeConfiguration.HasZombieCategory((int)type, ZombieCategory.BigZombie);

    public static string GetZombieName(ZombieType type)
    {
        return type.ToString();
    }

}

