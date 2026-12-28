using UnityEngine;

public class Plantern : Plant
{
    protected GameObject lanternLight;
    protected Vector3 lightPos;

    private float _pulseTimer = 5f;
    private bool IsBasePlantern => thePlantType == (int)MixData.PlantType.Plantern;

    protected override void Start()
    {
        base.Start();
        Transform lightTr = transform.Find("Light");
        if (lightTr != null)
        {
            lanternLight = lightTr.gameObject;
            lightPos = lightTr.position;
        }

        if (IsBasePlantern)
        {
            GameAPP.PlaySound(85, 0.5f, 1f);
            GetLight();
            GridLight.AttachTo(this);
        }
    }

    public GameObject GetLight()
    {
        if (lanternLight == null)
        {
            Transform lightTr = transform.Find("Light") ?? transform.Find("light");
            if (lightTr != null)
            {
                lanternLight = lightTr.gameObject;
                lightPos = lightTr.position;
            }
        }
        if (lanternLight != null) lanternLight.SetActive(true);
        return lanternLight;
    }

    protected override void Update()
    {
        base.Update();
        if (IsBasePlantern)
        {
            if (thePlantHealth > 0)
            {
                if (lanternLight != null)
                {
                    lightPos = transform.position + Vector3.up * 0.5f;
                    lanternLight.transform.position = lightPos;
                }
            }
            return;
        }

        if (GameAPP.theGameStatus != 0)
        {
            return;
        }
        _pulseTimer -= Time.deltaTime;
        if (_pulseTimer <= 0f)
        {
            _pulseTimer = 5f;
            if (board != null && board.plantArray != null)
            {
                foreach (GameObject pGo in board.plantArray)
                {
                    if (pGo != null && pGo.TryGetComponent<LanternPumpkin>(out var lp))
                    {
                        if (Mathf.Abs(lp.thePlantColumn - thePlantColumn) <= 1 && Mathf.Abs(lp.thePlantRow - thePlantRow) <= 1)
                        {
                            lp.Recover(50);
                        }
                    }
                }
            }
        }
    }

    public override void DieEventMustExecute(DieReason reason = DieReason.Default)
    {
        if (IsBasePlantern) return;
        EventManager.RemoveOwner(this);
        EvolutionFogSystem.UnregisterLightPlant(this);
        if (board != null)
            AoeDamage.SmallBomb(transform.position, 2.0f, LayerMask.GetMask("Zombie"), thePlantRow, Port41ContentBootstrap.GetPlantAttackDamage(this, 300), thePlantType);
    }
}

/// <summary>
/// The light level a plant gives to the cells around it, which Lumos plants read with GetLightLevel.
/// It follows the plant when moved and is taken back when the plant goes.
/// </summary>
public class GridLight : MonoBehaviour
{
    // Almanac ranges: cells either side of the plant, and the level given. Sea Lantern, Lumos Pumpkin
    // and the Lumos umbrellas manage their own light.
    private static readonly System.Collections.Generic.Dictionary<int, (int radius, int level)> Sources =
        new System.Collections.Generic.Dictionary<int, (int, int)>
        {
            { (int)MixData.PlantType.Plantern, (1, 1) },
            { 949, (1, 1) },    // Ultimate Plantern
            { 982, (2, 3) },    // Gold three-line Plantern
            { 1195, (0, 1) },   // Lumos Pot
            { 1309, (1, 1) },   // Lumos Wall-nut
            { 1338, (1, 1) },   // Ice Plantern
            { 1341, (1, 1) },   // Doom Plantern
            { 1379, (1, 3) },   // Three-line Plantern
        };

    private Plant plant;
    private GridSystem grid;
    private BoardGrid center;
    private Vector2Int cell;
    private (int radius, int level) light;

    public static void AttachTo(Plant plant)
    {
        if (plant != null && Sources.ContainsKey((int)plant.thePlantType) && !plant.TryGetComponent<GridLight>(out _))
            plant.gameObject.AddComponent<GridLight>().Refresh();
    }

    private void Update() => Refresh();

    private void OnDisable() => Release();

    private void Refresh()
    {
        if (plant == null && !TryGetComponent(out plant)) return;
        var board = plant.board;
        if (board == null || plant.thePlantHealth <= 0 || !Sources.TryGetValue((int)plant.thePlantType, out var wanted))
        {
            Release();
            return;
        }
        var current = board.gridSystem ?? board.EnsureGridSystem();
        var next = current?.GetGrid(plant.thePlantColumn, plant.thePlantRow);
        if (next == center && wanted == light) return;

        Release();
        if (next == null) return;
        grid = current;
        center = next;
        cell = new Vector2Int(plant.thePlantColumn, plant.thePlantRow);
        light = wanted;
        Add(light.level);
    }

    private void Release()
    {
        if (center != null && grid.GetGrid(cell.x, cell.y) == center) Add(-light.level);
        center = null;
        grid = null;
    }

    private void Add(int amount)
    {
        for (int column = cell.x - light.radius; column <= cell.x + light.radius; column++)
            for (int row = cell.y - light.radius; row <= cell.y + light.radius; row++)
            {
                var tile = grid.GetGrid(column, row);
                if (tile != null) tile.lightLevel += amount;
            }
    }
}
