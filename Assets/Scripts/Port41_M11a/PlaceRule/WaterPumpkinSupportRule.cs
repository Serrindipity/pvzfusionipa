using System.Collections.Generic;

namespace PlaceRule
{
    public class WaterPumpkinSupportRule : IPlantPlaceRule
    {
        public bool Check(Board board, BoardGrid grid, int plantType)
        {
            if (grid == null) return false;
            if (grid.boxType != BoxType.Water) return true;
            return HasSupport(grid.GetPlantsOnLayer(Layer.Lily)) || HasSupport(grid.GetPlantsOnLayer(Layer.Default));
        }

        public static bool HasSupport(IReadOnlyList<Plant> plants)
        {
            if (plants == null) return false;
            for (int i = 0; i < plants.Count; i++)
            {
                Plant p = plants[i];
                if (p == null) continue;
                switch (p.thePlantType)
                {
                    case (int)MixData.PlantType.LilyPad:   // LilyPad
                    case (int)MixData.PlantType.CattailGirl:  // CattailGirl
                    case (int)MixData.PlantType.Tower_lilyPad:  // Tower_lilyPad
                    case (int)MixData.PlantType.SolarLily:  // SolarLily
                    case (int)MixData.PlantType.UltimateCattail:  // UltimateCattail
                    case (int)MixData.PlantType.CattailPlant: // CattailPlant
                    case (int)MixData.PlantType.IceCattail: // IceCattail
                    case (int)MixData.PlantType.FireCattail: // FireCattail
                    case (int)MixData.PlantType.SniperLily: // SniperLily
                        return true;
                }
            }
            return false;
        }
    }
}
