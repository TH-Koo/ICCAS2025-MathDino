using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Localization;

public class AnalysisManager : MonoBehaviour
{
    [Header("UI Buttons")]
    public Button totalButton;
    public Button verbalButton;
    public Button practicalButton;
    public Button arithmeticButton;
    public Button menuButton;

    [Header("Graph")]
    public RectTransform graphAreaPanel;
    public GameObject[] pointObjects = new GameObject[11];
    public RectTransform linePrefab;                 // 템플릿(씬에 비활성 상태)
    private readonly List<RectTransform> lineSegments = new List<RectTransform>();

    [Header("Texts")]
    public TextMeshProUGUI improvementText;
    public TextMeshProUGUI categoryNameText;
    public TextMeshProUGUI averageAccuracyText;

    [Header("Title (Localized Image)")]
    public Image analysisTitleImage;          // "Analysis" 텍스트 대신 이미지
    public Sprite title_koKR;
    public Sprite title_enUS;
    public Sprite title_enUK;
    public Sprite title_deDE;
    public Sprite title_fallback;

    [Header("Localization Keys")]
    public LocalizedString averageKey;        // SmartString: "Average : {0}%"
    public LocalizedString improvementKey;
    public LocalizedString totalKey;
    public LocalizedString verbalKey;
    public LocalizedString practicalKey;
    public LocalizedString arithmeticKey;

    [Header("Graph Animation")]
    public bool enableGraphAnimation = true;
    [Tooltip("점 하나가 목표까지 올라가는 시간")]
    public float pointAnimDuration = 0.45f;
    [Tooltip("점마다 지연(스템거)")]
    public float pointStagger = 0.04f;
    [Tooltip("두 점 사이의 선이 그려지는 시간")]
    public float lineAnimDuration = 0.35f;
    public AnimationCurve animCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    private enum Category { Total, Verbal, Practical, Arithmetic }
    private Category currentCategory = Category.Total;

    private List<GameResultData> gameResults = new List<GameResultData>();

    void Start()
    {
        totalButton.onClick.AddListener(() => { currentCategory = Category.Total; DrawGraph(); SFXManager.Instance?.PlayClick(); });
        verbalButton.onClick.AddListener(() => { currentCategory = Category.Verbal; DrawGraph(); SFXManager.Instance?.PlayClick(); });
        practicalButton.onClick.AddListener(() => { currentCategory = Category.Practical; DrawGraph(); SFXManager.Instance?.PlayClick(); });
        arithmeticButton.onClick.AddListener(() => { currentCategory = Category.Arithmetic; DrawGraph(); SFXManager.Instance?.PlayClick(); });
        menuButton.onClick.AddListener(() => { UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu"); SFXManager.Instance?.PlayClick(); });

        // 템플릿(원본) 항상 비활성
        if (linePrefab != null) linePrefab.gameObject.SetActive(false);

        UpdateTitleImage();
        gameResults = DataManager.Instance.GetAnalysisResults();
        DrawGraph();
    }

    void UpdateTitleImage()
    {
        if (analysisTitleImage == null) return;

        string code = (DataManager.Instance != null ? DataManager.Instance.GetLanguageCode() : "en-US").Replace('_', '-');

        Sprite pick = title_fallback;
        switch (code)
        {
            case "ko-KR": pick = title_koKR ? title_koKR : title_fallback; break;
            case "en-US": pick = title_enUS ? title_enUS : title_fallback; break;
            case "en-UK": pick = title_enUK ? title_enUK : title_fallback; break;
            case "de-DE": pick = title_deDE ? title_deDE : title_fallback; break;
            default:      pick = title_fallback; break;
        }

        analysisTitleImage.sprite = pick;
        analysisTitleImage.enabled = (pick != null);
        analysisTitleImage.SetAllDirty();
    }

    void DrawGraph()
    {
        // 혹시 템플릿 켜져 있으면 매번 꺼줌(안전장치)
        if (linePrefab != null && linePrefab.gameObject.activeSelf)
            linePrefab.gameObject.SetActive(false);

        UpdateTitleImage();

        // 점 숨김 + 기존 선 제거
        foreach (var point in pointObjects)
            if (point != null) point.SetActive(false);
        ClearLines();

        if (gameResults == null || gameResults.Count == 0)
        {
            improvementText.text = "No data available.";
            categoryNameText.text = "";
            averageAccuracyText.text = "";
            return;
        }

        // 최신 순 정렬
        gameResults.Sort((a, b) => b.timestamp.CompareTo(a.timestamp));

        // 유효 정확도 수집
        List<float> validAccuracies = new List<float>();
        foreach (var data in gameResults)
        {
            float acc = GetAccuracy(data, currentCategory);
            if (!float.IsNaN(acc)) validAccuracies.Add(acc);
        }

        // 향상도
        if (validAccuracies.Count < 2)
        {
            improvementText.text = "Not enough data.";
        }
        else
        {
            float first = validAccuracies[validAccuracies.Count - 1];
            float last  = validAccuracies[0];
            int improvement = Mathf.RoundToInt((last - first) * 100f);
            improvementText.text = improvementKey.GetLocalizedString(improvement);
        }

        // 평균
        if (validAccuracies.Count > 0)
        {
            float avg = 0f;
            foreach (var a in validAccuracies) avg += a;
            avg /= validAccuracies.Count;
            UpdateTexts(avg);
        }
        else
        {
            averageAccuracyText.text = averageKey.GetLocalizedString(0);
            UpdateCategoryName();
        }

        // 좌표 세팅 (점은 먼저 올라오고, 그 다음 선을 그릴 거라서 위치만 계산해 둠)
        int pointCount = Mathf.Min(gameResults.Count, pointObjects.Length);
        Vector2[] allPositions = new Vector2[pointCount];
        bool[] hasValue = new bool[pointCount];
        RectTransform[] activePoints = new RectTransform[pointCount];

        for (int i = 0; i < pointCount; i++)
        {
            float acc = GetAccuracy(gameResults[i], currentCategory); // 0~1
            bool valid = !float.IsNaN(acc);

            float y = valid ? Mathf.Lerp(-400f, 400f, acc) : 0f;     // -400~400
            float x = GetXPosition(pointObjects.Length - 1 - i);
            Vector2 target = new Vector2(x, y);

            allPositions[i] = target;
            hasValue[i] = valid;

            int idx = pointObjects.Length - 1 - i;
            if (valid && pointObjects[idx] != null)
            {
                var go  = pointObjects[idx];
                var prt = go.GetComponent<RectTransform>();

                // 애니메이션을 위해 시작 위치는 바닥(-400)에서
                Vector2 start = new Vector2(target.x, -400f);

                go.SetActive(true);
                prt.anchoredPosition = enableGraphAnimation ? start : target;

                // 레이어: 점은 항상 앞
                prt.SetAsLastSibling();

                // 말풍선 스크립트(% 세팅)
                var tip = go.GetComponent<PointTooltip>();
                if (tip == null) tip = go.AddComponent<PointTooltip>();
                tip.myRect = prt;
                tip.SetData(Mathf.RoundToInt(acc * 100f));

                activePoints[i] = prt;
            }
        }

        // 선을 배치할 레이어(점들 바로 뒤)
        int lineLayerIndex = int.MaxValue;
        foreach (var p in pointObjects)
        {
            if (p != null && p.activeSelf)
            {
                int idx = p.transform.GetSiblingIndex();
                if (idx < lineLayerIndex) lineLayerIndex = idx;
            }
        }
        if (lineLayerIndex == int.MaxValue) lineLayerIndex = 0;

        if (enableGraphAnimation)
        {
            // 1) 점 먼저 애니메이션
            StartCoroutine(AnimatePointsThenLines(activePoints, allPositions, hasValue, lineLayerIndex));
        }
        else
        {
            // 애니메이션 없이 즉시 점/선 표시
            Vector2? lastValidPos = null;
            for (int i = 0; i < pointCount; i++)
            {
                if (!hasValue[i]) continue;
                if (lastValidPos.HasValue)
                    CreateLineAnimated(lastValidPos.Value, allPositions[i], lineLayerIndex, false);
                lastValidPos = allPositions[i];
            }
        }
    }

    IEnumerator AnimatePointsThenLines(RectTransform[] points, Vector2[] targets, bool[] hasValue, int lineLayerIndex)
    {
        // 포인트 각각 위로 상승
        int lastIndex = -1;
        for (int i = 0; i < points.Length; i++)
        {
            if (points[i] == null || !hasValue[i]) continue;
            lastIndex = i;
            StartCoroutine(AnimatePointTo(points[i],
                                          new Vector2(targets[i].x, -400f),
                                          targets[i],
                                          pointAnimDuration,
                                          pointStagger * i));
        }

        // 모든 점 애니메이션이 끝날 때까지 대기
        float totalWait = 0f;
        if (lastIndex >= 0)
            totalWait = pointStagger * lastIndex + pointAnimDuration;
        yield return new WaitForSeconds(totalWait + 0.02f);

        // 2) 그 다음 선을 애니메이션으로 그리기
        Vector2? lastValidPos = null;
        for (int i = 0; i < targets.Length; i++)
        {
            if (!hasValue[i]) continue;
            if (lastValidPos.HasValue)
            {
                CreateLineAnimated(lastValidPos.Value, targets[i], lineLayerIndex, true);
                // 선도 자연스럽게 이어지도록 약간의 간격
                yield return new WaitForSeconds(0.02f);
            }
            lastValidPos = targets[i];
        }
    }

    IEnumerator AnimatePointTo(RectTransform rt, Vector2 from, Vector2 to, float duration, float delay)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);

        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = animCurve.Evaluate(Mathf.Clamp01(t / duration));
            rt.anchoredPosition = Vector2.LerpUnclamped(from, to, k);
            yield return null;
        }
        rt.anchoredPosition = to;
    }

    // 선: 시작점 기준(pivot = 0,0.5), 점 뒤/배경 앞. animate=true면 그려지는 애니메이션.
    void CreateLineAnimated(Vector2 start, Vector2 end, int siblingIndex, bool animate)
    {
        Vector2 dir = end - start;
        float length = dir.magnitude;

        RectTransform line = Instantiate(linePrefab, graphAreaPanel);
        if (!line.gameObject.activeSelf) line.gameObject.SetActive(true);

        // 왼쪽 끝이 시작점이 되도록 pivot 고정
        line.pivot = new Vector2(0f, 0.5f);
        line.anchoredPosition = start;
        line.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

        // 시각화 보장
        var img = line.GetComponent<Image>();
        if (img == null) img = line.gameObject.AddComponent<Image>();
        img.raycastTarget = false;
        if (img.color.a <= 0.01f) img.color = new Color(0.7f, 1f, 0.7f, 1f); // 보기 쉬운 연두

        // 레이어: 배경 앞, 점 뒤
        line.SetSiblingIndex(Mathf.Clamp(siblingIndex, 0, graphAreaPanel.childCount - 1));

        if (!animate)
        {
            // 즉시 완성
            line.sizeDelta = new Vector2(length, 7f);
        }
        else
        {
            // 길이 0에서 목표 길이까지 성장
            line.sizeDelta = new Vector2(0f, 7f);
            StartCoroutine(AnimateLineGrow(line, length, lineAnimDuration));
        }

        lineSegments.Add(line);
    }

    IEnumerator AnimateLineGrow(RectTransform line, float targetLength, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = animCurve.Evaluate(Mathf.Clamp01(t / duration));
            line.sizeDelta = new Vector2(Mathf.LerpUnclamped(0f, targetLength, k), line.sizeDelta.y);
            yield return null;
        }
        line.sizeDelta = new Vector2(targetLength, line.sizeDelta.y);
    }

    void UpdateTexts(float avg)  // avg: 0~1
    {
        averageAccuracyText.text = averageKey.GetLocalizedString(Mathf.RoundToInt(avg * 100f));
        UpdateCategoryName();
    }

    void UpdateCategoryName()
    {
        switch (currentCategory)
        {
            case Category.Total:      categoryNameText.text = totalKey.GetLocalizedString(); break;
            case Category.Verbal:     categoryNameText.text = verbalKey.GetLocalizedString(); break;
            case Category.Practical:  categoryNameText.text = practicalKey.GetLocalizedString(); break;
            case Category.Arithmetic: categoryNameText.text = arithmeticKey.GetLocalizedString(); break;
        }
    }

    void ClearLines()
    {
        foreach (var line in lineSegments)
            if (line != null) Destroy(line.gameObject);
        lineSegments.Clear();
    }

    float GetXPosition(int index)
    {
        float spacing = 1000f / (pointObjects.Length - 1);
        return -500f + index * spacing;
    }

    float GetAccuracy(GameResultData data, Category cat)
    {
        switch (cat)
        {
            case Category.Verbal:
                return data.verbal_total == 0 ? float.NaN : (float)data.verbal_correct / data.verbal_total;
            case Category.Practical:
                return data.practical_total == 0 ? float.NaN : (float)data.practical_correct / data.practical_total;
            case Category.Arithmetic:
                return data.arithmetic_total == 0 ? float.NaN : (float)data.arithmetic_correct / data.arithmetic_total;
            case Category.Total:
                int totalCorrect = data.verbal_correct + data.practical_correct + data.arithmetic_correct;
                int totalCount = data.verbal_total + data.practical_total + data.arithmetic_total;
                return totalCount == 0 ? float.NaN : (float)totalCorrect / totalCount;
            default:
                return float.NaN;
        }
    }
}
