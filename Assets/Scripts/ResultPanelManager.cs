using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class ResultPanelManager : MonoBehaviour
{
    [Header("UI 연결")]
    public GameObject resultPanel;
    public GameObject topPanel;
    public GameObject blackOverlay;

    [Header("결과 문구 이미지")]
    public Image adviceImage;
    public Sprite excellentSprite;
    public Sprite greatSprite;
    public Sprite cheerUpSprite;

    public TextMeshProUGUI feedbackText;
    public Image medalImage;

    public Sprite goldMedal;
    public Sprite silverMedal;
    public Sprite bronzeMedal;

    [Header("결과 텍스트 (유형별)")]
    public TextMeshProUGUI verbalResultText;
    public TextMeshProUGUI practicalResultText;
    public TextMeshProUGUI arithmeticResultText;

    [Header("총 점수 텍스트")]
    public TextMeshProUGUI scoreText;

    [Header("결과 슬라이더 (유형별 정확도)")]
    public Slider verbalSlider;
    public Slider practicalSlider;
    public Slider arithmeticSlider;

    [Header("총합(전체) 정확도")]
    public Slider totalSlider;                       // ✅ 새로 추가: 전체 정확도 슬라이더 (0~1)
    public TextMeshProUGUI totalResultText;         // ✅ 새로 추가: 전체 정답/전체 문제 텍스트 (퍼센트 X)

    [Header("Gemini 연동")]
    [SerializeField] private GeminiRequester geminiRequester;

    private int verbalTotal, verbalCorrect;
    private int practicalTotal, practicalCorrect;
    private int arithmeticTotal, arithmeticCorrect;
    private int totalScore;
    private float playDuration;

    void Start()
    {
        resultPanel.SetActive(false);
        if (geminiRequester == null)
        {
            geminiRequester = FindFirstObjectByType<GeminiRequester>();
            if (geminiRequester == null)
                Debug.LogError("Start()에서 GeminiRequester를 찾을 수 없습니다.");
        }
    }

    public void ShowResultPanel()
    {
        Debug.Log("[ResultPanelManager] ShowResultPanel 실행");

        if (topPanel != null) topPanel.SetActive(false);
        resultPanel.SetActive(true);

        int totalCorrect = verbalCorrect + practicalCorrect + arithmeticCorrect;
        int totalQuestions = verbalTotal + practicalTotal + arithmeticTotal;
        float accuracy = totalQuestions > 0 ? (float)totalCorrect / totalQuestions : 0f;

        // === 전체 정확도 UI 갱신 (텍스트는 퍼센트 없이 '맞춘개수 / 전체개수') ===
        if (totalSlider != null)
        {
            totalSlider.maxValue = 1f;
            totalSlider.value = accuracy;
        }
        if (totalResultText != null)
        {
            totalResultText.text = $"{totalCorrect} / {totalQuestions}";
        }

        // === 결과 문구 이미지(정확도 기반) ===
        if (accuracy >= 0.9f)
            adviceImage.sprite = excellentSprite;
        else if (accuracy >= 0.75f)
            adviceImage.sprite = greatSprite;
        else
            adviceImage.sprite = cheerUpSprite;

        // Gemini 프롬프트 준비
        string currentLang = DataManager.Instance.GetLanguageCode();
        string language = currentLang switch
        {
            "ko-KR" => "Korean",
            "de-DE " => "German",
            "en-UK" => "British English",
            _ => "English"
        };

        feedbackText.text = $"Loading...";

        string prompt =
            $"You are the teacher Jane character in the treatment game for dyscalculia(3 specific type). " +
            $"You should give advice to users who are 6-12 years old based on the results of the game. " +
            $"The user got the {verbalCorrect} right out of {verbalTotal} in the verbal type. " +
            $"In the practical type, user got {practicalCorrect} right out of {practicalTotal}. " +
            $"In the arithmetical type, user got {arithmeticCorrect} right out of {arithmeticTotal}. " +
            $"Please kindly and easily advise me on how to study based on these results within 1 Sentence in {language}. " +
            $"Please skip greetings.";

        if (geminiRequester == null)
        {
            Debug.LogError("ResultPanelManager: GeminiRequester가 할당되지 않았습니다.");
        }
        else
        {
            StartCoroutine(geminiRequester.RequestGeminiFeedback(prompt, response =>
            {
                feedbackText.text = response;
            }));
        }

        // 메달
        medalImage.sprite = accuracy >= 0.9f ? goldMedal :
                            accuracy >= 0.75f ? silverMedal : bronzeMedal;

        // 정답/전체 문제 텍스트 표시(유형별)
        verbalResultText.text = $"{verbalCorrect} / {verbalTotal}";
        practicalResultText.text = $"{practicalCorrect} / {practicalTotal}";
        arithmeticResultText.text = $"{arithmeticCorrect} / {arithmeticTotal}";

        // 슬라이더 값 반영(유형별)
        verbalSlider.maxValue = 1f;
        practicalSlider.maxValue = 1f;
        arithmeticSlider.maxValue = 1f;

        verbalSlider.value = verbalTotal > 0 ? (float)verbalCorrect / verbalTotal : 0f;
        practicalSlider.value = practicalTotal > 0 ? (float)practicalCorrect / practicalTotal : 0f;
        arithmeticSlider.value = arithmeticTotal > 0 ? (float)arithmeticCorrect / arithmeticTotal : 0f;

        // 점수 텍스트
        scoreText.text = totalScore.ToString();

        // 블랙 오버레이 페이드아웃
        if (blackOverlay != null)
            StartCoroutine(FadeOutBlackOverlay());

        // Firestore 업로드
        UploadResultIfNeeded();
    }

    private IEnumerator FadeOutBlackOverlay()
    {
        CanvasGroup canvasGroup = blackOverlay.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            Debug.LogWarning("BlackOverlay에 CanvasGroup이 없음");
            yield break;
        }

        float duration = 1.5f;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, t / duration);
            yield return null;
        }

        blackOverlay.SetActive(false);
    }

    private void UploadResultIfNeeded()
    {
        if (DataManager.Instance == null || DataManager.Instance.GetIsGuest()) return;

        GameResultData result = new GameResultData
        {
            user_id = DataManager.Instance.GetUserId(),
            score = totalScore,
            verbal_total = verbalTotal,
            verbal_correct = verbalCorrect,
            practical_total = practicalTotal,
            practical_correct = practicalCorrect,
            arithmetic_total = arithmeticTotal,
            arithmetic_correct = arithmeticCorrect,
            duration_ms = (long)(playDuration * 1000),
            timestamp = DateTime.UtcNow
        };

        FirestoreUploader.Instance.UploadGameResult(result);
    }

    public void SetResultData(int score,
                              int vTotal, int vCorrect,
                              int pTotal, int pCorrect,
                              int aTotal, int aCorrect,
                              float duration)
    {
        totalScore = score;
        verbalTotal = vTotal;
        verbalCorrect = vCorrect;
        practicalTotal = pTotal;
        practicalCorrect = pCorrect;
        arithmeticTotal = aTotal;
        arithmeticCorrect = aCorrect;
        playDuration = duration;

        Debug.Log($"[ResultPanelManager] SetResultData 호출됨");
        Debug.Log($"점수: {totalScore}, 어휘: {verbalCorrect}/{verbalTotal}, 실용: {practicalCorrect}/{practicalTotal}, 연산: {arithmeticCorrect}/{arithmeticTotal}, 시간: {duration}");
    }

    public void OnAnalysisButton() => SceneManager.LoadScene("AnalysisScene");
    public void OnRestartButton() => SceneManager.LoadScene("GameScene");
    public void OnMenuButton() => SceneManager.LoadScene("MainMenu");
}
