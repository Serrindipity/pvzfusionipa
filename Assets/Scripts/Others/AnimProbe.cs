using System;
using System.Collections;
using System.Text;
using UnityEngine;

// TEMPORARY diagnostic for the invisible zombie preview. Runs only when PVZ_ANIM_PROBE is set.
internal sealed class AnimProbe : MonoBehaviour
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
	private static void Boot()
	{
		if (Environment.GetEnvironmentVariable("PVZ_ANIM_PROBE") == null) return;
		DontDestroyOnLoad(new GameObject("AnimProbe").AddComponent<AnimProbe>().gameObject);
	}

	private IEnumerator Start()
	{
		yield return new WaitForSecondsRealtime(8f);
		var source = GameAPP.zombiePrefab[0];
		var controller = source.GetComponent<Animator>().runtimeAnimatorController;
		string[] names = { "static", "animatorBeforeChildren", "animatorAfterChildren", "rootMotion", "fullPrefab" };
		for (int i = 0; i < names.Length; i++)
		{
			var origin = new Vector3(1000f + i * 100f, 0f, 0f);
			GameObject unit;
			if (i == 4)
			{
				unit = Instantiate(source, origin, Quaternion.identity);
				foreach (var script in unit.GetComponentsInChildren<MonoBehaviour>()) script.enabled = false;
			}
			else
			{
				unit = new GameObject(names[i]);
				unit.SetActive(false);
				unit.transform.localScale = source.transform.localScale;
				if (i == 1) unit.AddComponent<Animator>().runtimeAnimatorController = controller;
				Copy(source.transform, unit.transform);
				if (i >= 2)
				{
					var animator = unit.AddComponent<Animator>();
					animator.applyRootMotion = i == 3;
					animator.runtimeAnimatorController = controller;
				}
				unit.SetActive(true);
				unit.transform.position = origin;
			}
			Report(names[i] + " frame0", unit, origin);
			yield return new WaitForSecondsRealtime(1f);
			Report(names[i] + " 1s", unit, origin);
			Destroy(unit);
		}
		Debug.Log("[AnimProbe] done");
	}

	private static void Copy(Transform source, Transform target)
	{
		if (source.TryGetComponent<SpriteRenderer>(out var from))
		{
			var to = target.gameObject.AddComponent<SpriteRenderer>();
			to.sprite = from.sprite;
			to.sharedMaterial = from.sharedMaterial;
			to.color = from.color;
			to.sortingOrder = from.sortingOrder;
		}
		foreach (Transform child in source)
		{
			var node = new GameObject(child.name).transform;
			node.SetParent(target, false);
			node.localPosition = child.localPosition;
			node.localRotation = child.localRotation;
			node.localScale = child.localScale;
			node.gameObject.SetActive(child.gameObject.activeSelf);
			Copy(child, node);
		}
	}

	private static void Report(string label, GameObject unit, Vector3 origin)
	{
		var text = new StringBuilder($"[AnimProbe] {label}: rootAt={unit.transform.position - origin} scale={unit.transform.localScale}");
		if (unit.TryGetComponent<Animator>(out var animator))
			text.Append($" animator enabled={animator.enabled} bound={animator.hasBoundPlayables} state={animator.GetCurrentAnimatorStateInfo(0).shortNameHash}");
		int shown = 0;
		foreach (var part in unit.GetComponentsInChildren<SpriteRenderer>())
		{
			if (part.enabled && part.sprite != null && part.color.a > 0f) shown++;
			if (part.name == "Zombie_body" || part.name == "Zombie_head")
				text.Append($" | {part.name} local={part.transform.localPosition} scale={part.transform.localScale} rot={part.transform.localEulerAngles} size={part.bounds.size} centre={part.bounds.center - origin} color={part.color}");
		}
		Debug.Log(text.Append($" | drawable={shown}").ToString());
	}
}
