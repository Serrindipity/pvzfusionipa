using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// The list screens (statistics, help, missions, synergies) come with a 100-wide holder placed for
// a far wider screen, which put everything outside the visible list. These place rows inside it.
public static class MenuScrollLayout
{
    private const float Margin = 10f;

    /// <summary>Stretches a grid across the scroll content, as many columns as fit.</summary>
    public static void FitGrid(RectTransform grid, RectTransform content, int count, Vector2 spacing)
    {
        if (grid == null || content == null || !grid.TryGetComponent<GridLayoutGroup>(out var layout)) return;
        PinToTop(grid);
        grid.anchoredPosition = new Vector2(0f, -Margin);
        layout.constraint = GridLayoutGroup.Constraint.Flexible;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.spacing = spacing;
        Canvas.ForceUpdateCanvases();
        float width = content.rect.width - 2f * Margin;
        layout.cellSize = new Vector2(Mathf.Min(layout.cellSize.x, width), layout.cellSize.y);
        int columns = Mathf.Max(1, Mathf.FloorToInt((width + spacing.x) / (layout.cellSize.x + spacing.x)));
        float height = Mathf.CeilToInt(count / (float)columns) * (layout.cellSize.y + spacing.y) + 2f * Margin;
        grid.sizeDelta = new Vector2(-2f * Margin, height);
        content.sizeDelta = new Vector2(content.sizeDelta.x, height);
    }

    /// <summary>Places full-width rows one under another. A height of 0 keeps each row's own.</summary>
    public static void Stack(RectTransform content, IEnumerable<RectTransform> rows, float gap, float rowHeight = 0f)
    {
        Canvas.ForceUpdateCanvases();
        float y = Margin;
        foreach (var row in rows)
        {
            float height = rowHeight > 0f ? rowHeight : row.rect.height;
            float width = Mathf.Min(row.rect.width, content.rect.width - 2f * Margin);
            if (row.TryGetComponent<TMPro.TMP_Text>(out var text))
            {
                width = content.rect.width - 8f * Margin;
                text.enableWordWrapping = true;
                height = text.GetPreferredValues(text.text, width, 0f).y;
            }
            row.anchorMin = row.anchorMax = new Vector2(0.5f, 1f);
            row.pivot = new Vector2(0.5f, 1f);
            row.sizeDelta = new Vector2(width, height);
            row.anchoredPosition = new Vector2(0f, -y);
            y += height + gap;
        }
        content.sizeDelta = new Vector2(content.sizeDelta.x, y + Margin);
    }

    private static void PinToTop(RectTransform rect)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 1f);
    }
}
