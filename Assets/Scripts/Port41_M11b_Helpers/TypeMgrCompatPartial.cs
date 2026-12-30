using UnityEngine;
using PlantType = MixData.PlantType;

public partial class TypeMgr : MonoBehaviour
{
    public static bool BigNut(PlantType theSeedType) => BigNut((int)theSeedType);
    public static bool BigNut(int theSeedType) => TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.BigNutPlants);
    public static bool BigZombie(ZombieType theZombieType) => IsBigZombie(theZombieType);
    public static bool IsDriverZombie(int zombieType) => IsDriverZombie((ZombieType)zombieType);
    public static bool WaterZombie(int zombieType) => WaterZombie((ZombieType)zombieType);
    public static bool UncrashablePlant(int plantType) => TypeConfiguration.HasPlantCategory(plantType, PlantCategory.UncrashablePlants);
    public static bool IsCaltrop(PlantType theSeedType) => IsCaltrop((int)theSeedType);
    public static bool DoubleBoxPlants(PlantType thePlantType) => DoubleBoxPlants((int)thePlantType);
    public static bool DoubleBoxPlants(int thePlantType) => TypeConfiguration.HasPlantCategory(thePlantType, PlantCategory.DoubleBoxPlants);
    public static bool EliteZombie(ZombieType theZombieType) => TypeConfiguration.HasZombieCategory((int)theZombieType, ZombieCategory.EliteZombie);
    public static bool FlyingPlants(PlantType thePlantType) => FlyingPlants((int)thePlantType);
    public static bool FlyingPlants(int thePlantType) => TypeConfiguration.HasPlantCategory(thePlantType, PlantCategory.FlyingPlants);

    public static void GetPlantTag(Plant plant)
    {
        if (plant == null) return;
        plant.isPot = IsPot(plant.thePlantType);
        plant.isLily = IsLily(plant.thePlantType);
        plant.isPumpkin = IsPumpkin(plant.thePlantType);
        plant.isFly = FlyingPlants(plant.thePlantType);
    }

    public static bool IsAirShipZombie(ZombieType theZombieType) => TypeConfiguration.HasZombieCategory((int)theZombieType, ZombieCategory.IsAirShipZombie);
    public static bool IsClassicPlant(PlantType thePlantType) => TypeConfiguration.HasPlantCategory((int)thePlantType, PlantCategory.ClassicPlant);
    public static bool IsFirePlant(PlantType theSeedType) => TypeConfiguration.HasPlantCategory((int)theSeedType, PlantCategory.FirePlants);
    public static bool IsIcePlant(PlantType theSeedType) => TypeConfiguration.HasPlantCategory((int)theSeedType, PlantCategory.IcePlants);
    public static bool IsMagnetPlants(PlantType thePlantType) => TypeConfiguration.HasPlantCategory((int)thePlantType, PlantCategory.MagnetPlants);
    public static bool IsPuff(PlantType theSeedType) => IsPuff((int)theSeedType);
    public static bool IsPuff(int theSeedType) => TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.PuffPlants);
    public static bool IsPumpkin(PlantType theSeedType) => IsPumpkin((int)theSeedType);
    public static bool IsPumpkin(int theSeedType) => TypeConfiguration.HasPlantCategory(theSeedType, PlantCategory.PumpkinPlants);
    public static bool IsPurplePlant(PlantType theSeedType) => TypeConfiguration.HasPlantCategory((int)theSeedType, PlantCategory.PurplePlants);
    public static bool IsSmallRangeLantern(PlantType theSeedType) => IsTorch(theSeedType)
        || TypeConfiguration.HasPlantCategory((int)theSeedType, PlantCategory.SmallPlanternPlants);
    public static bool IsSnowPlant(PlantType theSeedType) => TypeConfiguration.HasPlantCategory((int)theSeedType, PlantCategory.SnowSources) || TypeConfiguration.HasPlantCategory((int)theSeedType, PlantCategory.SnowExtras);
    public static bool IsSpickRock(PlantType theSeedType) => TypeConfiguration.HasPlantCategory((int)theSeedType, PlantCategory.SpikeRockPlants);
    public static bool IsTorch(PlantType theSeedType) => TypeConfiguration.HasPlantCategory((int)theSeedType, PlantCategory.TorchPlants);
    public static bool IsVirtualPlant(PlantType theSeedType) => TypeConfiguration.HasPlantCategory((int)theSeedType, PlantCategory.VirtualPlants);
    public static bool NotRandomBungiZombie(ZombieType theZombieType) => TypeConfiguration.HasZombieCategory((int)theZombieType, ZombieCategory.NotRandomBungiZombie);
    public static bool UltiZombie_level_water(ZombieType zombieType) => TypeConfiguration.HasZombieCategory((int)zombieType, ZombieCategory.UltieZombie_level_water);
    public static bool UmbrellaPlants(PlantType thePlantType) => TypeConfiguration.HasPlantCategory((int)thePlantType, PlantCategory.UmbrellaPlants);
    public static bool UncrashablePlant(Plant plant) => plant != null && TypeConfiguration.HasPlantCategory(plant.thePlantType, PlantCategory.UncrashablePlants);
    public static bool UselessHypnoZombie(ZombieType theZombieType) => TypeConfiguration.HasZombieCategory((int)theZombieType, ZombieCategory.UselessHypnoZombie);
    public static bool IsSquash(PlantType theSeedType) => IsSquash((int)theSeedType);
    public static bool IsSquash(int theSeedType) => theSeedType is (int)MixData.PlantType.Squash or (int)MixData.PlantType.Squalour or (int)MixData.PlantType.UltimateTorch or (int)MixData.PlantType.NuclearSquash or (int)MixData.PlantType.JalaSquash or (int)MixData.PlantType.FireSquash or (int)MixData.PlantType.SquashTorch or (int)MixData.PlantType.IceSquash or (int)MixData.PlantType.HypnoSquash or (int)MixData.PlantType.SquashNut or (int)MixData.PlantType.IronSquash or (int)MixData.PlantType.SquashMelon or (int)MixData.PlantType.CherrySquash or (int)MixData.PlantType.DoomSquash or (int)MixData.PlantType.SunSquash or (int)MixData.PlantType.PotatoSquash or (int)MixData.PlantType.SquashCorn or (int)MixData.PlantType.PeaSquash or (int)MixData.PlantType.CabbageSquash or (int)MixData.PlantType.ChomperSquash or (int)MixData.PlantType.StarSquash or (int)MixData.PlantType.CactusSquash or (int)MixData.PlantType.MagnetSquash or (int)MixData.PlantType.UmbrellaSquash or (int)MixData.PlantType.GarlicSquash or (int)MixData.PlantType.SilverSquash or (int)MixData.PlantType.GoldSquash or (int)MixData.PlantType.LanternSquash or (int)MixData.PlantType.MagnetSquashNut;
    public static bool IsWheat(int theSeedType) => theSeedType == (int)MixData.PlantType.Wheat;
}
