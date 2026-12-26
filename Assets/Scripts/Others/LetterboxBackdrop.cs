using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Fills the screen around the 16:9 game frame without stretching anything. In a level, this camera
/// draws the same world as the main camera at the same pixel scale, so the scenery continues past the
/// frame. UI canvases belong to the main camera only, so in menus it shows the menu's own background
/// artwork, dimmed and scaled to cover the screen. Gameplay, UI layout and touch stay inside the frame.
/// </summary>
[DefaultExecutionOrder(10000)] // After everything that moves or zooms the main camera.
[RequireComponent(typeof(Camera))]
internal sealed class LetterboxBackdrop : MonoBehaviour
{
	private const float ArtworkSearchInterval = 0.25f;
	// A background image covers at least this much of the frame.
	private const float MinimumCoverage = 0.9f;
	private static readonly Color Dim = new Color(0.45f, 0.45f, 0.45f, 1f);

	private readonly Vector3[] corners = new Vector3[4];
	private Camera backdrop;
	private Image artwork;
	private float nextSearch;

	private void Awake()
	{
		backdrop = GetComponent<Camera>();

		var canvasObject = new GameObject("Letterbox artwork", typeof(Canvas));
		canvasObject.transform.SetParent(transform, false);
		var canvas = canvasObject.GetComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceCamera;
		canvas.worldCamera = backdrop;
		canvas.sortingOrder = short.MinValue;

		artwork = new GameObject("Artwork", typeof(RectTransform)).AddComponent<Image>();
		artwork.transform.SetParent(canvasObject.transform, false);
		artwork.color = Dim;
		artwork.raycastTarget = false;
		artwork.enabled = false;
	}

	private void LateUpdate()
	{
		var view = Camera.main;
		if (view == null || view == backdrop) return;
		MatchWorld(view);
		ShowMenuArtwork();
	}

	private void MatchWorld(Camera view)
	{
		if (!view.orthographic || view.rect.height <= 0f)
		{
			backdrop.cullingMask = 0;
			return;
		}
		backdrop.cullingMask = view.cullingMask;
		backdrop.orthographic = true;
		backdrop.orthographicSize = view.orthographicSize / view.rect.height;
		backdrop.nearClipPlane = view.nearClipPlane;
		backdrop.farClipPlane = view.farClipPlane;
		// The frame need not be centred on screen (uneven safe area), so shift to keep pixels aligned.
		float height = 2f * backdrop.orthographicSize;
		float width = height * backdrop.aspect;
		var offset = new Vector3((view.rect.center.x - 0.5f) * width, (view.rect.center.y - 0.5f) * height, 0f);
		var source = view.transform;
		backdrop.transform.SetPositionAndRotation(source.position - source.rotation * offset, source.rotation);
	}

	private void ShowMenuArtwork()
	{
		// A level's own scenery fills the sides.
		if (GameAPP.board != null)
		{
			artwork.enabled = false;
			nextSearch = 0f;
			return;
		}
		if (Time.unscaledTime >= nextSearch)
		{
			nextSearch = Time.unscaledTime + ArtworkSearchInterval;
			var found = FindBackground(GameAPP.canvasUp) ?? FindBackground(GameAPP.canvas);
			artwork.enabled = found != null;
			if (found != null) artwork.sprite = found;
		}
		if (artwork.enabled) CoverScreen();
	}

	/// <summary>The front-most opaque image that covers the frame, if any.</summary>
	private Sprite FindBackground(GameObject root)
	{
		if (root == null || !(root.transform is RectTransform frame)) return null;
		var images = root.GetComponentsInChildren<Image>();
		for (int i = images.Length - 1; i >= 0; i--)
		{
			var image = images[i];
			if (!image.enabled || image.sprite == null || image.color.a < 0.99f) continue;
			image.rectTransform.GetWorldCorners(corners);
			Vector2 size = frame.InverseTransformPoint(corners[2]) - frame.InverseTransformPoint(corners[0]);
			if (size.x >= frame.rect.width * MinimumCoverage && size.y >= frame.rect.height * MinimumCoverage)
				return image.sprite;
		}
		return null;
	}

	private void CoverScreen()
	{
		var parent = (RectTransform)artwork.transform.parent;
		Vector2 screen = parent.rect.size;
		Vector2 art = artwork.sprite.rect.size;
		if (art.x <= 0f || art.y <= 0f) return;
		artwork.rectTransform.sizeDelta = art * Mathf.Max(screen.x / art.x, screen.y / art.y);
	}
}
