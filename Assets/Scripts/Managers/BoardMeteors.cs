using System.Collections;
using UnityEngine;
using PlantType = MixData.PlantType;

/// <summary>
/// The meteors plants call down: Stardrop's timed and Lumos meteors and the Starfruit Emperor's.
/// The timers follow the original's Board.MeteoriteUpdate.
/// </summary>
public partial class Board
{
    private const float EmperorMeteorCooldown = 15f;
    private const float SummonDelay = 0.5f;     // the plants' summoning animation

    // All timers run from the start of the level, whether or not anything can call a meteor yet.
    private float _stardropMeteorCountDown = 50f;
    private float _emperorMeteorCountDown = EmperorMeteorCooldown;

    /// <summary>Perk 1017 doubles how fast every meteor cooldown runs.</summary>
    private static float MeteorCooldownRate => Lawnf.TravelAdvanced(1017) ? 2f : 1f;

    private void PlantMeteorUpdate(float dt)
    {
        float elapsed = dt * MeteorCooldownRate;

        if (bigStarActiveCountDown > 0f)
            bigStarActiveCountDown = Mathf.Max(0f, bigStarActiveCountDown - elapsed);

        if ((_stardropMeteorCountDown -= elapsed) <= 0f)
        {
            int stardrops = Lawnf.GetPlantCount((int)PlantType.SuperStar, this);
            _stardropMeteorCountDown = StardropMeteorCooldown(stardrops);
            if (stardrops > 0) Summon(PlantType.SuperStar, () => CreateStardropMeteor(lumos: false));
        }

        if ((_emperorMeteorCountDown -= elapsed) <= 0f)
        {
            _emperorMeteorCountDown = EmperorMeteorCooldown;
            if (Lawnf.GetPlantCount((int)PlantType.UltimateStar, this) > 0)
                Summon(PlantType.UltimateStar, () => CreateEmperorMeteor());
        }
    }

    internal static float StardropMeteorCooldown(int stardrops) =>
        stardrops >= 13 ? 25f : stardrops >= 10 ? 30f : stardrops >= 7 ? 35f : stardrops >= 4 ? 40f : 50f;

    /// <summary>A Stardrop at Lumos level 4 calls this every frame; the cooldown is shared by all of them.</summary>
    public void TryCreateLumosMeteor()
    {
        if (bigStarActiveCountDown > 0f) return;
        bigStarActiveCountDown = bigStarActiveMaxTime;
        Summon(PlantType.SuperStar, () => CreateStardropMeteor(lumos: true));
    }

    private void Summon(PlantType caller, System.Action createMeteor)
    {
        GameAPP.PlaySound(83, 0.5f, 1f);
        foreach (var plant in Lawnf.GetAllPlants(this))
            if (plant.thePlantType == (int)caller) plant.TriggerAnimation("summon");
        StartCoroutine(After(SummonDelay, createMeteor));
    }

    private static IEnumerator After(float seconds, System.Action action)
    {
        yield return new WaitForSeconds(seconds);
        action();
    }

    public BigStar CreateStardropMeteor(bool lumos) => CreatePlantMeteor(
        PlantType.SuperStar, lumos ? BigStarType.SuperStar : BigStarType.Default, lumos ? 40 : 20);

    public BigStar CreateEmperorMeteor() =>
        CreatePlantMeteor(PlantType.UltimateStar, BigStarType.UltimateStar, 100);

    private BigStar CreatePlantMeteor(PlantType source, BigStarType kind, int starDamage)
    {
        var meteor = CreateActiveMateorite();
        meteor.type = (int)kind;
        meteor.fromType = source;
        meteor.baseDamage = 1800;
        meteor.bulletDamage = starDamage;
        return meteor;
    }
}
