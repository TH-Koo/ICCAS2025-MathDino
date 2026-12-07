using UnityEngine;

public class TooltipController : MonoBehaviour
{
    public static TooltipController Instance { get; private set; }

    [Header("References")]
    public RectTransform graphPanel;   // AnalysisManager.graphAreaPanel
    public TooltipBubble bubble;       // TooltipBubble 프리팹 인스턴스 (씬에 1개)

    // 현재 말풍선의 소유 점
    private PointTooltip currentOwner;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (bubble != null) bubble.Hide();
    }

    public void Toggle(PointTooltip owner, Vector2 anchoredPos, int percent)
    {
        // 같은 점 다시 클릭 → 토글(숨김)
        if (currentOwner == owner && bubble != null && bubble.IsVisible)
        {
            Hide();
            return;
        }

        Show(owner, anchoredPos, percent);
    }

    public void Show(PointTooltip owner, Vector2 anchoredPos, int percent)
    {
        if (bubble == null || graphPanel == null) return;

        // 다른 점이 띄우고 있던 거면 먼저 숨김
        if (bubble.IsVisible && currentOwner != owner)
            Hide();

        currentOwner = owner;
        bubble.ShowAt(graphPanel, anchoredPos, percent + "%");
    }

    public void Hide()
    {
        if (bubble == null) return;
        bubble.Hide();
        currentOwner = null;
    }
}
