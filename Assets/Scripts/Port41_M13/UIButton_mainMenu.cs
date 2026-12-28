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

public class UIButton_mainMenu : UIButton, ICanvasRaycastFilter
{
    [SerializeField]
    private ButtonState _state;

    public ButtonState State { get; set; }

    public UIButton_mainMenu()
    {
    }

    // The menu's buttons are slanted stones whose rectangles overlap their neighbors',
    // so taps go by the outline authored as a polygon collider.
    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        if (!TryGetComponent<PolygonCollider2D>(out var outline)) return true;
        return RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, screenPoint,
                eventCamera, out var local)
            && Contains(outline.GetPath(0), local - outline.offset);
    }

    // Even-odd rule. The physics query is not used: it lags behind a menu that has just moved.
    private static bool Contains(Vector2[] polygon, Vector2 point)
    {
        bool inside = false;
        for (int i = 0, j = polygon.Length - 1; i < polygon.Length; j = i++)
        {
            Vector2 a = polygon[i], b = polygon[j];
            if ((a.y > point.y) != (b.y > point.y) && point.x < (b.x - a.x) * (point.y - a.y) / (b.y - a.y) + a.x)
                inside = !inside;
        }
        return inside;
    }
                    protected override void OnMouseEnter()
    {
        if (!UIModalInput.CanReceive(this)) return;
        base.OnMouseEnter();
        CursorChange.SetClickCursor();
        if (image != null && highLightSprite != null) image.sprite = highLightSprite;
        GameAPP.PlaySound(27);
    }
    protected override void OnMouseUpAsButton()
    {
        base.OnMouseUpAsButton();
        CursorChange.SetDefaultCursor();
    }
}
