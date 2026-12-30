using TMPro;
using UnityEngine;
using UnityEngine.UI;

// On a touch screen there is no cursor showing what is in hand. While the next tap on the lawn
// would use something, this frames the screen, says what, and offers a way to put it down.
public sealed class ArmedToolIndicator : MonoBehaviour
{
    private const float FrameWidth = 10f;
    private static readonly Color Highlight = new Color32(255, 196, 40, 235);

    private GameObject view;
    private RectTransform banner;
    private TextMeshProUGUI label;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        var host = new GameObject(nameof(ArmedToolIndicator));
        DontDestroyOnLoad(host);
        host.AddComponent<ArmedToolIndicator>().Build();
    }

    private void Build()
    {
        view = new GameObject("View", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        view.transform.SetParent(transform, false);
        var canvas = view.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500;
        var scaler = view.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 1f;

        Edge("Top", new Vector2(0f, 1f), Vector2.one, new Vector2(0f, FrameWidth));
        Edge("Bottom", Vector2.zero, new Vector2(1f, 0f), new Vector2(0f, FrameWidth));
        Edge("Left", Vector2.zero, new Vector2(0f, 1f), new Vector2(FrameWidth, 0f));
        Edge("Right", new Vector2(1f, 0f), Vector2.one, new Vector2(FrameWidth, 0f));

        // The whole banner is the cancel button, so it is easy to hit.
        var panel = Box("Banner", view.transform, Highlight);
        banner = panel.rectTransform;
        // Top right, under the level buttons: the strip there is above the lawn, and the bottom row is not.
        banner.anchorMin = banner.anchorMax = banner.pivot = Vector2.one;
        banner.sizeDelta = new Vector2(600f, 96f);
        panel.gameObject.AddComponent<Button>().onClick.AddListener(() => Mouse.Instance?.CancelArmed());

        label = new GameObject("Label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        label.transform.SetParent(banner, false);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = Vector2.one;
        label.rectTransform.sizeDelta = new Vector2(-32f, 0f);
        label.font = Resources.Load<TMP_FontAsset>("fonts/Dynamic") ?? label.font;
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 20f;
        label.fontSizeMax = 40f;
        label.color = new Color32(48, 26, 4, 255);
        label.raycastTarget = false;
        view.SetActive(false);
    }

    private Image Box(string name, Transform parent, Color color)
    {
        var box = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
        box.transform.SetParent(parent, false);
        box.color = color;
        return box;
    }

    private void Edge(string name, Vector2 min, Vector2 max, Vector2 size)
    {
        var edge = Box(name, view.transform, Highlight);
        edge.raycastTarget = false;
        var rect = edge.rectTransform;
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.pivot = (min + max) * 0.5f;
        rect.sizeDelta = size;
    }

    private void LateUpdate()
    {
        var mouse = Mouse.Instance;
        string action = mouse != null && Board.Instance != null && GameAPP.theGameStatus == 0
            ? mouse.ArmedAction : null;
        if (view.activeSelf != (action != null)) view.SetActive(action != null);
        if (action == null) return;
        label.text = $"Next tap: {action}\n<size=70%>Tap here to cancel</size>";
        float scale = view.GetComponent<Canvas>().scaleFactor;
        float inset = scale > 0f ? (Screen.width - Screen.safeArea.xMax) / scale : 0f;
        banner.anchoredPosition = new Vector2(-inset - 14f, -96f);
    }
}
