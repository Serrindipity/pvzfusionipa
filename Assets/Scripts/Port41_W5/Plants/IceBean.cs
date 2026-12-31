using System.Collections.Generic;
using UnityEngine;

public class IceBean : Plant
{
    protected override void Awake()
    {
        base.Awake();
        isFly = true;
        Transform sh = transform.Find("Shoot");
        if (sh == null) sh = transform.Find("shoot");
        if (sh == null && transform.Find("Shadow") == null)
        {
            var shadowGo = new GameObject("Shadow");
            shadowGo.transform.SetParent(transform, false);
        }
    }

    protected override void Start()
    {
        base.Start();
        EvolutionSnowSystem.RegisterSnowImmunePlant(this);
        SetAttributeCountdown(1f);
    }

    // Planted on a Snow Pea, the bean turns it into a Magic Snow Pea, as in the original.
    public override void AttributeEvent()
    {
        if (board == null || GameAPP.theGameStatus != 0) return;
        foreach (var plant in Lawnf.Get1x1Plants(thePlantColumn, thePlantRow))
        {
            if (plant == null || plant.thePlantType != (int)MixData.PlantType.SnowPeaShooter) continue;
            int column = thePlantColumn, row = thePlantRow;
            plant.Die(2);
            Die(2);
            CreatePlant.Instance.SetPlant(column, row, (int)MixData.PlantType.MagicSnowPea, isFreeSet: true);
            return;
        }
    }
}
