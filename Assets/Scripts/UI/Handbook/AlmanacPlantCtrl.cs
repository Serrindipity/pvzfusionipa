using System.Collections.Generic;
using UnityEngine;

public class AlmanacPlantCtrl : MonoBehaviour
{
	public int plantSelected = -1;

	public string cardGroupPath;

	private GameObject localShowPlant;

	private GameObject localCardBank;

	private GameObject localMixGroup;

	private GameObject basicCard;

	private RectTransform indexRoot;
	private EvolutionCardPanel evolutionPanel;

	private Vector3 v = new Vector3(5.45f, 1.4f, 0f);

	private void Start()
	{
		cardGroupPath = "UI/Almanac/MixGroups/Plant";
		basicCard = base.transform.GetChild(0).gameObject;
		AlmanacMgr.BeginVisit();
	}

	public void AttachEvolutionIndex()
	{
		if (indexRoot != null || GameAPP.canvasUp == null || EvolutionCardIndex.GetRegisteredIds().Count == 0)
		{
			return;
		}
		indexRoot = new GameObject("Almanac evolution controls", typeof(RectTransform)).GetComponent<RectTransform>();
		indexRoot.SetParent(GameAPP.canvasUp.transform, false);
		indexRoot.anchorMin = Vector2.zero;
		indexRoot.anchorMax = Vector2.one;
		indexRoot.offsetMin = indexRoot.offsetMax = Vector2.zero;
		EvolutionCardPanel.CreateToggle(indexRoot, "演进图鉴", new Vector2(-24f, -24f), OpenEvolutionIndex);
		indexRoot.gameObject.SetActive(isActiveAndEnabled);
	}

	private void OnEnable()
	{
		if (indexRoot != null)
		{
			indexRoot.gameObject.SetActive(true);
		}
	}

	private void OnDisable()
	{
		if (evolutionPanel != null)
		{
			evolutionPanel.Close();
		}
		if (indexRoot != null)
		{
			indexRoot.gameObject.SetActive(false);
		}
	}

	private void OnDestroy()
	{
		if (indexRoot != null)
		{
			Destroy(indexRoot.gameObject);
		}
	}

	private void OpenEvolutionIndex()
	{
		evolutionPanel = EvolutionCardPanel.Open(indexRoot, "演进图鉴", new[] { "全部", "已解锁融合", "高阶" },
			GetEvolutionIds, AlmanacMgr.GetPlantName, SelectEvolutionPlant,
			searchAliases: M13AlmanacBrowser.PlantSearchAliases);
	}

	private static List<int> GetEvolutionIds(int filter)
	{
		List<int> ids = EvolutionCardIndex.GetRegisteredIds();
		if (filter == 1)
		{
			ids.RemoveAll(id => !EvolutionCardIndex.IsUnlocked(id) || !MixData.data.TryGetParents(id, out _, out _));
		}
		else if (filter == 2)
		{
			ids.RemoveAll(id => !EvolutionCardIndex.IsAdvanced(id));
		}
		return ids;
	}

	private void SelectEvolutionPlant(int seedType)
	{
		evolutionPanel.Close();
		ShowBasicCard();
		GetSeedType(seedType, false);
	}

	public void GetSeedType(int theSeedType, bool isBasicCard)
	{
		if (theSeedType == 100 || theSeedType == 101)
		{
			ShowMixGroup(theSeedType);
		}
		else
		{
			if (theSeedType == plantSelected)
			{
				return;
			}
			string path = GetPath(theSeedType);
			GameObject bank = Resources.Load<GameObject>(path);
			if (bank == null && path != DayBackground)
			{
				bank = Resources.Load<GameObject>(DayBackground);
			}
			if (bank == null)
			{
				return;
			}

			plantSelected = theSeedType;
			ReleasePreview(localShowPlant);
			ReleasePreview(localCardBank);
			localCardBank = Object.Instantiate(bank, transform);
			localCardBank.name = "CardBank";
			localCardBank.GetComponent<AlmanacMgr>().theSeedType = theSeedType;
			localShowPlant = CreatePlant.SetPlantInAlmamac(v, theSeedType);
			if (localShowPlant != null)
			{
				localShowPlant.transform.SetParent(transform, true);
			}
			if (isBasicCard)
			{
				ShowMixGroup(theSeedType);
			}
		}
	}

	private void ShowMixGroup(int seedType)
	{
		GameObject prefab = Resources.Load<GameObject>(cardGroupPath + seedType);
		if (prefab == null) return;

		ReleasePreview(localMixGroup);
		localMixGroup = Object.Instantiate(prefab, transform);
		basicCard.SetActive(false);
	}

	public void ShowBasicCard()
	{
		ReleasePreview(localMixGroup);
		localMixGroup = null;
		basicCard.SetActive(true);
		plantSelected = -1;
	}

	private static void ReleasePreview(GameObject preview)
	{
		if (preview == null) return;
		preview.SetActive(false);
		if (Application.isPlaying) Object.Destroy(preview);
		else Object.DestroyImmediate(preview);
	}

	private const string DayBackground = "UI/Almanac/PlantPrefabs/AlmanacDay";

	public static string GetPath(int theSeedType)
	{
		switch (theSeedType)
		{
		case (int)MixData.PlantType.SmallPuff:
		case (int)MixData.PlantType.FumeShroom:
		case (int)MixData.PlantType.HypnoShroom:
		case (int)MixData.PlantType.ScaredyShroom:
		case (int)MixData.PlantType.IceShroom:
		case (int)MixData.PlantType.DoomShroom:
		case (int)MixData.PlantType.HypnoEmperor:
		case (int)MixData.PlantType.UltimateFume:
		case (int)MixData.PlantType.PeaPuff:
		case (int)MixData.PlantType.DoublePuff:
		case (int)MixData.PlantType.PuffNut:
		case (int)MixData.PlantType.HypnoPuff:
		case (int)MixData.PlantType.HypnoFume:
		case (int)MixData.PlantType.ScaredyHypno:
		case (int)MixData.PlantType.ScaredFume:
		case (int)MixData.PlantType.SuperHypno:
		case (int)MixData.PlantType.SunShroom:
		case (int)MixData.PlantType.IcePuff:
		case (int)MixData.PlantType.SmallIceShroom:
		case (int)MixData.PlantType.IceFumeShroom:
		case (int)MixData.PlantType.IceScaredyShroom:
		case (int)MixData.PlantType.IceDoom:
		case (int)MixData.PlantType.IceHypno:
		case (int)MixData.PlantType.ScaredyDoom:
		case (int)MixData.PlantType.DoomFume:
		case (int)MixData.PlantType.PuffDoom:
		case (int)MixData.PlantType.HypnoDoom:
		case (int)MixData.PlantType.SuperFume:
		case (int)MixData.PlantType.GatlingPuff:
		case (int)MixData.PlantType.GloomShroom:
		case (int)MixData.PlantType.FireGloom:
		case (int)MixData.PlantType.IceGloom:
			return "UI/Almanac/PlantPrefabs/AlmanacNight";
		case (int)MixData.PlantType.LilyPad:
		case (int)MixData.PlantType.Tanglekelp:
		case (int)MixData.PlantType.CattailGirl:
		case (int)MixData.PlantType.Jalakelp:
		case (int)MixData.PlantType.Squashkelp:
		case (int)MixData.PlantType.Threekelp:
		case (int)MixData.PlantType.KelpTorch:
		case (int)MixData.PlantType.SuperKelp:
		case (int)MixData.PlantType.CattailPlant:
		case (int)MixData.PlantType.IceCattail:
		case (int)MixData.PlantType.FireCattail:
			return "UI/Almanac/PlantPrefabs/AlmanacPool";
		default:
			return DayBackground;
		}
	}
}
