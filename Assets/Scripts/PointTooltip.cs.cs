using UnityEngine;
using UnityEngine.EventSystems;

public class PointTooltip : MonoBehaviour, IPointerClickHandler
{
    public RectTransform myRect;   // 이 점의 RectTransform (인스펙터에서 지정 가능)
    private int percent;           // 이 점의 % (0~100)

    void Awake()
    {
        if (myRect == null) myRect = GetComponent<RectTransform>();
    }

    public void SetData(int percentValue)
    {
        percent = Mathf.Clamp(percentValue, 0, 100);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (TooltipController.Instance == null || myRect == null) return;
        TooltipController.Instance.Toggle(this, myRect.anchoredPosition, percent);
    }
}
