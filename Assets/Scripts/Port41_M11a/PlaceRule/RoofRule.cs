namespace PlaceRule
{
    public class RoofRule : IPlantPlaceRule
    {
        public bool Check(Board board, BoardGrid grid, int plantType)
        {
            if (grid == null) return false;
            if (grid.boxType != BoxType.Roof) return true;
            if (TypeMgr.IsCaltrop(plantType) || TypeMgr.IsWaterPlant(plantType))
            {
                return false;
            }
            return grid.HasPlantOnLayer(Layer.Pot);
        }
    }
}
