using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.Pool;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using SortingGroup = UnityEngine.Rendering.SortingGroup;
using SkeletonRenderer = Spine.Unity.SkeletonRenderer;
using PlantType = MixData.PlantType;
using Towards = Corner.Towards;
using BulletType = CreateBullet.BulletType;
using Layer = PlaceRule.Layer;
using BoardTag = Board.BoardTag;
using RhythmLevelData = RhythmGame.RhythmLevelData;
using EvolutionConfig = PlantEvolution.PlantEvolutionConfigLoader.EvolutionConfig;
using RouteConfig = PlantEvolution.PlantEvolutionConfigLoader.RouteConfig;
using StageConfig = PlantEvolution.PlantEvolutionConfigLoader.StageConfig;
using NumberField = GameLevel.EventNodes.EventDataEditorWindow.NumberField;
using AlmanacDataLoader = AlmanacData.AlmanacDataLoader;
using GameLevel;
using GameLevel.Scene;
using GameLevel.IZ;
using GameLevel.EventNodes;
using GameLevel.OnLine;
using GameLevel.Abyss;
using GameLevel.RogueShooting;
using Core.RightMenu;
using RhythmGame;
using RhythmGameEditor;
using ZenGarden;
using OpenBLive.Runtime;
using AutoChess;
using UI;
using ButtonState = MainMenu.ButtonState;
using Product = HoverGardenPanel.Product;
using TaskType = TreasureTask.TaskType;
using ItemGainEffect = TravelRogueManager.ItemGainEffect;

public class AdvantureHelpMenu : BaseMenu
{
    public TextMeshProUGUI sampleText;
    public RectTransform contant;

    public AdvantureHelpMenu()
    {
    }
    // Not Awake: the scroll view has no width until the menu is in place.
    private void Start() => InitText();
    private void InitText()
    {
        if (sampleText == null || contant == null) return;
        sampleText.gameObject.SetActive(false);
        for (int i = contant.childCount - 1; i >= 0; i--)
        {
            var ch = contant.GetChild(i);
            // Destroy disables at once, and a copy of a disabled label draws nothing,
            // so the holder of the sample has to stay.
            if (ch != null && !sampleText.transform.IsChildOf(ch))
                Destroy(ch.gameObject);
        }

        var lines = new List<string>
        {
            "<b>How Star Adventure works</b>",
            "1. Each chapter has main and side levels. Clearing a level earns star points.",
            "2. Spend star points on the talent screen for permanent upgrades.",
            "3. Completing a level's challenge lets you switch to its special reward on the achievements page."
        };
        for (int lv = 1; lv <= 6; lv++)
        {
            var prob = ZombieLevelDictionary.GetZombieLevelProbabilitySmart(lv);
            if (prob != null && prob.Count > 0)
            {
                string summary = string.Join(", ", prob.Select(kv => $"tier {kv.Key}: {kv.Value}%"));
                lines.Add($"Difficulty {lv} zombie tiers: {summary}");
            }
        }
        var rows = new List<RectTransform>();
        foreach (var line in lines)
        {
            var item = Instantiate(sampleText, contant, false);
            item.gameObject.SetActive(true);
            item.text = line;
            rows.Add(item.rectTransform);
        }
        MenuScrollLayout.Stack(contant, rows, 16f);
    }
}
