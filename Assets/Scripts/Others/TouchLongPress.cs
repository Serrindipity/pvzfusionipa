using System;
using UnityEngine;
using UnityEngine.EventSystems;

// Touch stand-in for a right-click: hold a finger still on the control.
internal sealed class TouchLongPress : MonoBehaviour
{
	private const float HoldSeconds = 0.5f;

	private PointerEventData pointer;
	private Action action;
	private Vector2 start;
	private float due;

	// Call from OnPointerDown. Dragging (to scroll) or lifting early cancels.
	internal static void Begin(GameObject owner, PointerEventData eventData, Action held)
	{
		if (owner == null || eventData == null || held == null || eventData.pointerId < 0) return;
		if (!owner.TryGetComponent<TouchLongPress>(out var press)) press = owner.AddComponent<TouchLongPress>();
		press.pointer = eventData;
		press.action = held;
		press.start = eventData.position;
		press.due = Time.unscaledTime + HoldSeconds;
		press.enabled = true;
	}

	private void Update()
	{
		if (pointer == null || !StillDown(out var position)
			|| (position - start).magnitude > Mathf.Max(10f, Screen.dpi * 0.1f))
		{
			enabled = false;
			return;
		}
		if (Time.unscaledTime < due) return;
		enabled = false;
		// Lifting the finger afterwards must not also count as a tap.
		pointer.eligibleForClick = false;
		action();
	}

	private bool StillDown(out Vector2 position)
	{
		for (int i = 0; i < Input.touchCount; i++)
		{
			var touch = Input.GetTouch(i);
			if (touch.fingerId != pointer.pointerId) continue;
			position = touch.position;
			return touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled;
		}
		position = default;
		return false;
	}

	private void OnDisable()
	{
		pointer = null;
		action = null;
	}
}
