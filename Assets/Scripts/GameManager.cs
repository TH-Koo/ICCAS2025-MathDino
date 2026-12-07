using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI")]
    public GameObject topPanel;
    public GameObject gameOverPopup;
    public Image blackOverlay;

    [Header("애니메이션 및 연출")]
    public GameObject dinoRoarObject;

    [Header("전환 설정")]
    public float fadeDuration = 1.5f;

    [Header("결과 패널 관리자")]
    public ResultPanelManager resultPanelManager;

    private bool isGameOverShown = false;

    // 결과 저장용 변수
    private int verbalTotal, verbalCorrect;
    private int practicalTotal, practicalCorrect;
    private int arithmeticTotal, arithmeticCorrect;
    private int totalScore;
    private int playTimeInSeconds;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        gameOverPopup.SetActive(false);
        blackOverlay.gameObject.SetActive(false);
        dinoRoarObject.SetActive(false);
    }

    public void ShowGameOver()
    {
        if (isGameOverShown) return;

        isGameOverShown = true;

        // === 항상 유저 레벨 업데이트 포함 ===
        SaveGameResult();

        // 게임 진행 중지
        QuizSystem quizSystem = FindFirstObjectByType<QuizSystem>();
        if (quizSystem != null)
        {
            quizSystem.StopQuiz();
            quizSystem.ForceHidePopups();
        }
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null) player.enabled = false;

        StartCoroutine(HandleGameOverSequence());
    }

    private IEnumerator HandleGameOverSequence()
    {
        yield return new WaitForSeconds(1f);

        blackOverlay.gameObject.SetActive(true);
        Color color = blackOverlay.color;
        color.a = 0f;
        blackOverlay.color = color;

        float t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            color.a = Mathf.Lerp(0f, 1f, t / fadeDuration);
            blackOverlay.color = color;
            yield return null;
        }

        dinoRoarObject.SetActive(true);
        topPanel.SetActive(false);
        gameOverPopup.SetActive(true);

        yield return new WaitForSeconds(0.3f);
        if (BGMManager.Instance != null)
        {
            BGMManager.Instance.PlayGameOverBGM();
        }
    }

    private void SaveGameResult()
    {
        // 각 유형별 정답/전체 횟수
        verbalTotal = DataManager.Instance.GetVerbalTotalCount();
        verbalCorrect = DataManager.Instance.GetVerbalCorrectCount();
        practicalTotal = DataManager.Instance.GetPracticalTotalCount();
        practicalCorrect = DataManager.Instance.GetPracticalCorrectCount();
        arithmeticTotal = DataManager.Instance.GetArithmeticTotalCount();
        arithmeticCorrect = DataManager.Instance.GetArithmeticCorrectCount();

        totalScore = DataManager.Instance.GetUserScore();
        playTimeInSeconds = DataManager.Instance.GetPlayTimeInSeconds();

        Debug.Log($"[GameManager] 결과 저장 완료 - 점수: {totalScore}, 시간: {playTimeInSeconds}s");
        Debug.Log($"[GameManager] 어휘: {verbalCorrect}/{verbalTotal}, 실용: {practicalCorrect}/{practicalTotal}, 연산: {arithmeticCorrect}/{arithmeticTotal}");

        // === 정답률 계산 ===
        int totalCorrect = verbalCorrect + practicalCorrect + arithmeticCorrect;
        int totalQuestions = verbalTotal + practicalTotal + arithmeticTotal;
        int correctRate = (totalQuestions > 0) ? Mathf.RoundToInt((float)totalCorrect / totalQuestions * 100f) : 0;

        // === 유저 레벨 업데이트 ===
        DataManager.Instance.UpdateLevel(correctRate);

        // === Firestore에 레벨 저장 ===
        StartCoroutine(SaveLevelToFirestoreCoroutine());
    }

    private IEnumerator SaveLevelToFirestoreCoroutine()
    {
        var task = DataManager.Instance.SaveLevelToFirestore();
        yield return new WaitUntil(() => task.IsCompleted);

        if (task.Exception != null)
            Debug.LogError("[GameManager] 레벨 Firestore 저장 실패: " + task.Exception);
        else
            Debug.Log("[GameManager] 레벨 Firestore 저장 완료");
    }

    public void OnContinueButtonPressed()
    {
        Debug.Log("결과 화면으로 전환합니다.");
        BGMManager.Instance.StopGameOverSound();

        if (gameOverPopup != null)
            gameOverPopup.SetActive(false);

        if (blackOverlay != null)
            blackOverlay.gameObject.SetActive(false);

        if (resultPanelManager != null)
        {
            resultPanelManager.SetResultData(
                totalScore,
                verbalTotal, verbalCorrect,
                practicalTotal, practicalCorrect,
                arithmeticTotal, arithmeticCorrect,
                playTimeInSeconds
            );

            resultPanelManager.ShowResultPanel();
        }
        else
        {
            Debug.LogError("ResultPanelManager가 할당되지 않았습니다.");
        }
    }
}
