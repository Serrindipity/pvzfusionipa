/// <summary>
/// The board each challenge level is played on, transcribed from the original's UIMgr.GetSceneType.
/// Levels that are not listed use the day lawn.
/// </summary>
internal static class ChallengeScenes
{
	private static readonly (SceneType scene, int[] levels)[] Table =
	{
		(SceneType.Night, new[] { 3, 4, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 78, 89, 94, 100, 102, 103, 106,
			115, 123, 124, 148, 175, 176, 177 }),
		(SceneType.Pool, new[] { 5, 6, 32, 33, 34, 90, 101, 105, 112, 121, 130, 132, 159, 169 }),
		(SceneType.NightPool, new[] { 42, 43, 44, 45, 46, 51, 54, 55, 57, 91, 125 }),
		(SceneType.Roof, new[] { 58, 59, 60, 62, 74, 75, 77, 87, 92, 99, 126, 150 }),
		(SceneType.Day_6, new[] { 38, 39, 65, 66, 68, 69, 79, 80, 86, 88, 93, 95, 96, 109, 110, 111, 114, 119, 120,
			127, 133, 134, 136, 167, 168, 173, 174 }),
		(SceneType.Night_6, new[] { 36, 67, 82, 98, 156, 157, 165 }),
		(SceneType.SuperDay, new[] { 47, 48, 50, 56, 81, 83, 97, 138 }),
		(SceneType.SuperPool, new[] { 49 }),
		(SceneType.Travel_roof, new[] { 71 }),
		(SceneType.MidDay, new[] { 104 }),
		(SceneType.BilliardBallDay, new[] { 116, 117 }),
		(SceneType.BilliardBallMidDay, new[] { 118 }),
		(SceneType.PVPScaryPot, new[] { 122 }),
		(SceneType.Snow, new[] { 128, 144 }),
		(SceneType.Chess, new[] { 131 }),
		(SceneType.Snow_6, new[] { 146, 170 }),
		(SceneType.River, new[] { 137 }),
		(SceneType.LongMap, new[] { 145, 149 }),
		(SceneType.TreasureBeach, new[] { 151 }),
		(SceneType.MidMap, new[] { 158 }),
		(SceneType.LavaBeach, new[] { 160 }),
		(SceneType.Day_bubble, new[] { 166 }),
		(SceneType.LavaPool, new[] { 171 }),
		(SceneType.PVPRandom, new[] { 172 }),
	};

	public static SceneType For(int level)
	{
		foreach (var (scene, levels) in Table)
			if (System.Array.IndexOf(levels, level) >= 0)
				return scene;
		return SceneType.Day;
	}
}
