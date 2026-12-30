using UnityEngine;

public class AlmanacCard : MonoBehaviour
{
	public enum CardNumber
	{
		OtherCard = -10,
		CattailGirl = -3,
		Wheat = -2,
		EndoFlame = -1,
		PeaShooter = 0,
		SunFlower = 1,
		CherryBomb = 2,
		WallNut = 3,
		PotatoMine = 4,
		Chomper = 5,
		Present = 6,
		Puff = 7,
		Fume = 8,
		Hypono = 9,
		ScaredyShroom = 10,
		IceShroom = 11,
		DoomShroom = 12,
		LilyPad = 13,
		Squash = 14,
		ThreePeater = 15,
		Tanglekelp = 16,
		Jalapeno = 17,
		Caltrop = 18,
		TorchWood = 19,
		TallNut = 20,
		GloomShroom = 21,
		SpikeRock = 22,
		Cattail = 23
	}

	public int theSeedType;

	public CardNumber number;

	public bool isBasicCard;

	private void Start()
	{
		if (!GameAPP.developerMode && !CheckUnlock((int)number))
		{
			Object.Destroy(base.gameObject);
		}
	}

	private void OnMouseDown()
	{
		if (EvolutionCardPanel.BlocksLegacyPointer) return;
		GameAPP.PlaySound(19);
		base.transform.parent.gameObject.transform.parent.gameObject.GetComponent<AlmanacPlantCtrl>().GetSeedType(theSeedType, isBasicCard);
		if (isBasicCard)
		{
			base.transform.GetChild(base.transform.childCount - 1).gameObject.GetComponent<SpriteRenderer>().material.SetFloat("_Brightness", 1f);
			CursorChange.SetDefaultCursor();
		}
	}

	private void OnMouseEnter()
	{
		if (EvolutionCardPanel.BlocksLegacyPointer) return;
		base.transform.GetChild(base.transform.childCount - 1).gameObject.GetComponent<SpriteRenderer>().material.SetFloat("_Brightness", 1.5f);
		CursorChange.SetClickCursor();
	}

	private void OnMouseExit()
	{
		base.transform.GetChild(base.transform.childCount - 1).gameObject.GetComponent<SpriteRenderer>().material.SetFloat("_Brightness", 1f);
		CursorChange.SetDefaultCursor();
	}

	private bool CheckUnlock(int theSeedType)
	{
		int num;
		switch (theSeedType)
		{
		case -3:
			if (GameAPP.survivalLevelCompleted[8])
			{
				return true;
			}
			return false;
		case -2:
			if (GameAPP.gameLevelCompleted[1])
			{
				return true;
			}
			return false;
		case -1:
			if (GameAPP.advLevelCompleted[13])
			{
				return true;
			}
			return false;
		case (int)MixData.PlantType.Peashooter:
		case (int)MixData.PlantType.SunFlower:
			num = 0;
			break;
		case (int)MixData.PlantType.CherryBomb:
			num = 1;
			break;
		case (int)MixData.PlantType.WallNut:
			num = 2;
			break;
		case (int)MixData.PlantType.PotatoMine:
			num = 4;
			break;
		case (int)MixData.PlantType.Chomper:
			num = 5;
			break;
		case (int)MixData.PlantType.SmallPuff:
			num = 6;
			break;
		case (int)MixData.PlantType.FumeShroom:
			num = 9;
			break;
		case (int)MixData.PlantType.HypnoShroom:
			num = 10;
			break;
		case (int)MixData.PlantType.ScaredyShroom:
			num = 11;
			break;
		case (int)MixData.PlantType.IceShroom:
			num = 13;
			break;
		case (int)MixData.PlantType.DoomShroom:
			num = 14;
			break;
		case (int)MixData.PlantType.LilyPad:
			num = 15;
			break;
		case (int)MixData.PlantType.Squash:
			num = 18;
			break;
		case (int)MixData.PlantType.ThreePeater:
			num = 19;
			break;
		case (int)MixData.PlantType.Tanglekelp:
			num = 20;
			break;
		case (int)MixData.PlantType.Jalapeno:
			num = 21;
			break;
		case (int)MixData.PlantType.Caltrop:
			num = 22;
			break;
		case (int)MixData.PlantType.TorchWood:
			num = 23;
			break;
		case (int)MixData.PlantType.SeaShroom:
			num = 24;
			break;
		case (int)MixData.PlantType.Plantern:
			num = 8;
			break;
		case (int)MixData.PlantType.Cactus:
			num = 17;
			break;
		case (int)MixData.PlantType.Blover:
			num = 25;
			break;
		case (int)MixData.PlantType.StarFruit:
			num = 26;
			break;
		default:
			return false;
		}
		if (num == 0)
		{
			return true;
		}
		if (GameAPP.advLevelCompleted[num])
		{
			return true;
		}
		return false;
	}
}
