namespace PlaceRule
{
    public class IceRoadRule : IPlantPlaceRule
    {
        public bool Check(Board board, BoardGrid grid, int plantType)
        {
            if (plantType == (int)MixData.PlantType.Gravebuster || plantType == (int)MixData.PlantType.Tower_gravebuster) // Gravebuster / Tower_gravebuster
            {
                return true;
            }
            if (board == null || grid == null || board.iceRoadX == null)
            {
                return true;
            }
            if (grid.theRow < 0 || grid.theRow >= board.iceRoadX.Length)
            {
                return true;
            }
            float boxX = Mouse.Instance != null
                ? Mouse.Instance.GetBoxXFromColumn(grid.theColumn)
                : (-4.8f + 1.35f * grid.theColumn);
            return boxX <= board.iceRoadX[grid.theRow];
        }
    }
}
