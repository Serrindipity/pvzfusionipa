using System.Collections;
using UnityEngine;

public class Producer : Plant
{
	protected override void Update()
	{
		base.Update();
		if (board != null && !board.isIZ && GameAPP.theGameStatus == 0)
		{
			ProducerUpdate();
		}
	}

	public override void ProducerUpdate()
	{
		bool classicSunflower = thePlantType == (int)MixData.PlantType.SunFlower;
		// Frozen or stopped producers make nothing.
		if (thePlantHealth <= 0 || anim != null && anim.speed == 0f
			|| classicSunflower && TryGetComponent<HoverGardenPlant>(out _)) return;

		thePlantProduceCountDown -= Time.deltaTime;
		if (!(thePlantProduceCountDown < 0f))
		{
			return;
		}
		thePlantProduceCountDown = thePlantProduceInterval * Random.Range(0.95f, 1.05f);
		foreach (Transform item in base.transform)
		{
			if (item.name == "Shadow")
			{
				continue;
			}
			if (item.childCount != 0)
			{
				foreach (Transform item2 in item.transform)
				{
					if (item2.TryGetComponent<SpriteRenderer>(out var component))
					{
						Material material = component.material;
						StartCoroutine(SunBright(material));
					}
				}
			}
			if (item.TryGetComponent<SpriteRenderer>(out var component2))
			{
				Material material2 = component2.material;
				StartCoroutine(SunBright(material2));
			}
		}
		Invoke("ProduceSun", 0.5f);
	}

	private IEnumerator SunBright(Material mt)
	{
		for (float j = 1f; j < 4f; j += 0.1f)
		{
			mt.SetFloat("_Brightness", j);
			yield return new WaitForFixedUpdate();
		}
		for (float j = 4f; j > 1f; j -= 0.1f)
		{
			mt.SetFloat("_Brightness", j);
			yield return new WaitForFixedUpdate();
		}
	}

    protected virtual void ProduceSun()
    {
        GameAPP.PlaySound(Random.Range(3, 5), 0.3f);
        if (CreateCoin.Instance != null)
            CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0);
        if (board != null && !board.isIZ && Lawnf.TravelAdvanced(AdvBuff.熠熠生辉))
            CreateCoin.Instance?.SetCoin(thePlantColumn, thePlantRow, 2, 0);
    }

	protected virtual void ProduceSunWithNoSound()
	{
		Random.Range(3, 5);
		CreateCoin.Instance.SetCoin(thePlantColumn, thePlantRow, 0, 0);
	}
}
