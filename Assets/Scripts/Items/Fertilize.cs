using UnityEngine;

public class Fertilize : Bucket
{
	private Plant theTargetPlant;

	private Animator anim;

	private bool isUsing;
	private bool isSpent;
	private Vector2Int? pendingCell;
	private Board owner;

	protected override void Start()
	{
		base.Start();
		anim = GetComponent<Animator>();
		gravity = 15f;
		if (pendingCell is Vector2Int cell)
		{
			pendingCell = null;
			UseOnCell(cell);
		}
	}

	protected override void Update()
	{
		if (isUsing || isSpent) return;
		PositionUpdate();
		if (m == null || m.theItemOnMouse != gameObject)
		{
			existTime += Time.deltaTime;
			if (existTime > 30f)
			{
				Object.Destroy(base.gameObject);
			}
		}
	}

	public override void Pick()
	{
		if (m == null || isUsing || isSpent) return;
		base.Pick();
		if (anim != null) anim.SetTrigger("idleToStatic");
	}

	public override void Use()
	{
		if (isUsing || isSpent || pendingCell.HasValue) return;
		owner = GetComponentInParent<Board>();
		if (owner == null) owner = Board.Instance;
		if (owner == null || owner != Board.Instance) return;

		var mouse = owner.GetComponent<Mouse>();
		if (mouse == null) return;
		var cell = new Vector2Int(mouse.theMouseColumn, mouse.theMouseRow);
		if (m == null)
		{
			pendingCell = cell;
			return;
		}
		UseOnCell(cell);
	}

	private void UseOnCell(Vector2Int cell)
	{
		var collider = GetComponent<Collider2D>();
		if (owner != null && owner == Board.Instance && owner.plantArray != null && anim != null)
		{
			foreach (GameObject entry in owner.plantArray)
			{
				if (entry == null || !entry.TryGetComponent<Plant>(out var plant) || plant.thePlantHealth <= 0
					|| plant.thePlantColumn != cell.x || plant.thePlantRow != cell.y)
					continue;

				theTargetPlant = plant;
				Vector3 origin = plant.shadow != null ? plant.shadow.transform.position : plant.transform.position;
				transform.position = new Vector3(origin.x, origin.y + 1.5f);
				isUsing = true;
				if (collider != null) collider.enabled = false;
				if (!anim.GetCurrentAnimatorStateInfo(0).IsName("static")) anim.SetTrigger("idleToStatic");
				anim.SetTrigger("staticToUse");
				GameAPP.PlaySound(65);
				return;
			}
		}
		if (collider != null) collider.enabled = true;
	}

	private void Upgrade()
	{
		if (!isUsing || isSpent) return;
		isSpent = true;
		if (owner == null || owner != Board.Instance || owner.plantArray == null
			|| theTargetPlant == null || theTargetPlant.board != owner || theTargetPlant.thePlantHealth <= 0)
		{
			Object.Destroy(gameObject);
			return;
		}
		int thePlantColumn = theTargetPlant.thePlantColumn;
		int thePlantRow = theTargetPlant.thePlantRow;
		GameObject[] plantArray = owner.plantArray;
		foreach (GameObject gameObject in plantArray)
		{
			if (gameObject == null || !gameObject.TryGetComponent<Plant>(out var component) || component.thePlantHealth <= 0
				|| component.thePlantRow != thePlantRow || component.thePlantColumn != thePlantColumn)
			{
				continue;
			}
			if (component.thePlantType == (int)MixData.PlantType.ObsidianSpike)
			{
				component.Recover(450);
			}
			else
			{
				component.Recover(component.thePlantMaxHealth);
			}
			if (component.attributeCountdown > 0f)
			{
				component.attributeCountdown = ((component.attributeCountdown > 0.5f) ? 0.5f : component.attributeCountdown);
			}
			if (component is ThreeChomper chomper) chomper.SwallowAllHeads();
			if (component is ThreeSeaShroom seaShroom) seaShroom.Mature();
			switch (component.thePlantType)
			{
			case (int)MixData.PlantType.WallNut:
				component.Die();
				CreatePlant.Instance.SetPlant(thePlantColumn, thePlantRow, (int)MixData.PlantType.TallNut, null, default(Vector2), isFreeSet: true);
				break;
			case (int)MixData.PlantType.DoomFume:
				component.GetComponent<DoomFume>().thePlantAttackCountDown = 0.5f;
				break;
			case (int)MixData.PlantType.SunShroom:
				component.GetComponent<SunShroom>().Grow();
				break;
			case (int)MixData.PlantType.DarkThreePeater:
				component.Die();
				CreatePlant.Instance.SetPlant(thePlantColumn, thePlantRow, (int)MixData.PlantType.ThreePeater, null, default(Vector2), isFreeSet: true);
				break;
			case (int)MixData.PlantType.Caltrop:
				component.Die();
				CreatePlant.Instance.SetPlant(thePlantColumn, thePlantRow, (int)MixData.PlantType.SpikeRock, null, default(Vector2), isFreeSet: true);
				break;
			case (int)MixData.PlantType.FumeShroom:
				component.Die();
				CreatePlant.Instance.SetPlant(thePlantColumn, thePlantRow, (int)MixData.PlantType.GloomShroom, null, default(Vector2), isFreeSet: true);
				break;
			case (int)MixData.PlantType.LilyPad:
			{
				bool flag = false;
				foreach (Transform item in gameObject.transform)
				{
					if (item.gameObject.CompareTag("Plant"))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					component.Die();
					CreatePlant.Instance.SetPlant(thePlantColumn, thePlantRow, (int)MixData.PlantType.CattailPlant, null, default(Vector2), isFreeSet: true);
				}
				break;
			}
			case (int)MixData.PlantType.JalaCaltrop:
				component.Die();
				CreatePlant.Instance.SetPlant(thePlantColumn, thePlantRow, (int)MixData.PlantType.FireSpikeRock, null, default(Vector2), isFreeSet: true);
				break;
			case (int)MixData.PlantType.IceFumeShroom:
				component.Die();
				CreatePlant.Instance.SetPlant(thePlantColumn, thePlantRow, (int)MixData.PlantType.IceGloom, null, default(Vector2), isFreeSet: true);
				break;
			}
		}
		Object.Destroy(base.gameObject);
	}
}
