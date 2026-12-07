using UnityEngine;
using TMPro;

public class TooltipBubble : MonoBehaviour
{
    public RectTransform root;         // this.transform as RectTransform
    public TextMeshProUGUI label;      // 퍼센트 텍스트
    public Vector2 offset = new Vector2(0, 36); // 점 위로 띄우는 오프셋

    void Awake()
    {
        if (root == null) root = transform as RectTransform;
        Hide();
    }

    public void ShowAt(RectTransform parentPanel, Vector2 anchoredPos, string text)
    {
        transform.SetParent(parentPanel, false);
        root.anchoredPosition = anchoredPos + offset;
        label.text = text;

        // 최상단으로
        root.SetAsLastSibling();
        gameObject.SetActive(true);
    }

    public void Hide() => gameObject.SetActive(false);

    public bool IsVisible => gameObject.activeSelf;
}
