using System.Collections.Generic;

/// <summary>
/// Which seed cards a challenge or survival level removes or re-prices, transcribed from the
/// original's CardUI.LevelLim. Shooting levels are not listed: they prepare their own bank.
/// </summary>
internal static class LevelSeedRules
{
    private sealed class Rule
    {
        private readonly bool allowList;
        private readonly HashSet<int> ids;
        private readonly Dictionary<int, int> prices;

        private Rule(bool allowList, int[] ids, Dictionary<int, int> prices)
        {
            this.allowList = allowList;
            this.ids = new HashSet<int>(ids);
            this.prices = prices;
        }

        public static Rule Only(int[] ids, Dictionary<int, int> prices = null) => new Rule(true, ids, prices);
        public static Rule Without(params int[] ids) => new Rule(false, ids, null);

        public bool Allows(int id) => ids.Contains(id) == allowList;
        public int? Price(int id) => prices != null && prices.TryGetValue(id, out int price) ? price : (int?)null;
    }

    private const int SunFlower = 1, Imitater = 245, LastStandLevel = 43, SeedRainLevel = 42;

    private static readonly int[] Presents = { 227, 229, 233, 245, 250, 256 };
    private static Dictionary<int, int> PresentPrices => new Dictionary<int, int> { { 233, 100 }, { 256, 200 } };
    private static readonly Rule TowerDefense = Rule.Without(SunFlower, 8, 233, 250, 253, 256);
    private static readonly Rule RandomMix = Rule.Without(6, 12, 15, 24, 27, 256);
    private static readonly Rule PricedPresents = Rule.Only(Presents, PresentPrices);

    private static readonly Dictionary<int, Rule> Challenge = new Dictionary<int, Rule>
    {
        { 15, Rule.Only(Presents) }, { 17, Rule.Only(Presents) },
        { 35, TowerDefense }, { 36, TowerDefense }, { 50, TowerDefense },
        { 81, TowerDefense }, { 83, TowerDefense }, { 97, TowerDefense },
        { 39, PricedPresents }, { 48, PricedPresents }, { 119, PricedPresents },
        { SeedRainLevel, Rule.Only(new[] { 12, 20, 22 }, new Dictionary<int, int> { { 12, 25 }, { 20, 100 }, { 22, 100 } }) },
        { LastStandLevel, Rule.Without(SunFlower, 233, 250, 253, 254, 256) },
        { 56, Rule.Only(new[] { 233, 245, 256 }, PresentPrices) },
        { 76, Rule.Only(new[] { SunFlower, 3 }) },
        { 109, RandomMix }, { 110, RandomMix },
    };

    private static readonly Dictionary<int, Rule> Survival = new Dictionary<int, Rule>
    {
        { 11, TowerDefense },
        { 12, Rule.Without(250) },
        { 15, PricedPresents },
    };

    private static Rule Current()
    {
        var table = GameAPP.theBoardType == (int)LevelType.Challenge ? Challenge
            : GameAPP.theBoardType == (int)LevelType.Survival ? Survival : null;
        return table != null && table.TryGetValue(GameAPP.theBoardLevel, out var rule) ? rule : null;
    }

    public static bool Bans(int id, bool isExtra)
    {
        var board = Board.Instance;
        if (GameAPP.theBoardType == (int)LevelType.Challenge)
        {
            // The dream boards take away the plants that would trivialise them.
            bool dream = GameAPP.theBoardLevel is 25 or 26 || board != null && board.boardTag.isScaredyDream;
            if (dream && id is 9 or 233 or 245 or 256) return true;
            // Last Stand keeps only the extra copy of the two small shooters.
            if (GameAPP.theBoardLevel == LastStandLevel && id is 6 or 19 && !isExtra) return true;
        }
        if (id == Imitater && board != null && board.boardTag.isIndestructible) return true;
        var rule = Current();
        return rule != null && !rule.Allows(id);
    }

    public static int? Price(int id) => Current()?.Price(id);

    /// <summary>Seed Rain's own recharge times, or null to keep the plant's.</summary>
    public static float? Recharge(int id) =>
        GameAPP.theBoardType == (int)LevelType.Challenge && GameAPP.theBoardLevel == SeedRainLevel
            ? id == 12 ? 15f : id is 20 or 22 ? 50f : (float?)null
            : null;
}
