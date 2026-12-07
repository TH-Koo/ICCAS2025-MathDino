using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;

public class QuizSystem : MonoBehaviour
{
    public FirestoreQuizLoader quizLoader;
    public MistakeManager mistakeManager; // 추가

    [Header("문제 텍스트 (UI용 TextMeshProUGUI)")]
    public TextMeshProUGUI questionText;

    [Header("선택지 텍스트 (3D TextMeshPro)")]
    public TextMeshPro option1Text;
    public TextMeshPro option2Text;

    [Header("선택지 오브젝트")]
    public GameObject option1Object;
    public GameObject option2Object;

    [Header("퀴즈 UI & 타이머")]
    public GameObject quizCanvas;
    public Slider countdownSlider;

    [Header("플레이어 위치 기준")]
    public Transform playerTransform;
    public float playerSpeed = 5f;
    public float quizDuration = 10f;

    [Header("정답/오답 팝업")]
    public GameObject correctPopup;
    public GameObject wrongPopup;

    // ===== 새로 추가: 유형/난이도 UI =====
    [Header("유형/난이도 표시 (이미지)")]
    public Image categoryImage;
    public Image difficultyImage;

    [Header("유형 스프라이트")]
    public Sprite categoryVerbalSprite;     // lexical/verbal
    public Sprite categoryPracticalSprite;  // practical
    public Sprite categoryArithmeticSprite; // arithmetic
    public Sprite categoryDefaultSprite;

    [Header("난이도 스프라이트")]
    public Sprite difficultyEasySprite;
    public Sprite difficultyMediumSprite;
    public Sprite difficultyHardSprite;
    public Sprite difficultyDefaultSprite;

    private QuizData currentQuiz;
    private bool isQuizActive = false;
    private bool isGameOver = false;
    private bool isAnswered = false;
    private float timeLeft = 10f;

    private List<QuizResultLog> quizLogs = new List<QuizResultLog>(); // 오답 로그 리스트 추가

    async void Start()
    {
        quizCanvas.SetActive(false);
        option1Object.SetActive(false);
        option2Object.SetActive(false);

        int level = DataManager.Instance.GetUserLevel();
        string langCode = DataManager.Instance.GetLanguageCode();

        await quizLoader.LoadQuizDataAsync(level, langCode);
        StartCoroutine(WaitForQuizLoadAndStart());
    }

    IEnumerator WaitForQuizLoadAndStart()
    {
        yield return new WaitUntil(() => quizLoader.IsQuizLoadCompleted);
        ShowNextQuiz();
    }

    void Update()
    {
        if (!isQuizActive || isGameOver) return;

        timeLeft -= Time.deltaTime;
        countdownSlider.value = timeLeft;

        if (timeLeft <= 0f)
        {
            Debug.Log("⏰ 제한 시간 초과 - 오답 처리");
            OnOptionCollision(false);
        }
    }

    void ShowNextQuiz()
    {
        if (isGameOver)
        {
            Debug.Log("[QuizSystem] 게임오버 상태 - 더 이상 문제 출제하지 않음");
            return;
        }

        // === 남은 시간이 문제 제한 시간보다 적으면 게임 종료 ===
        if (TimeManager.Instance.GetRemainingTime() < quizDuration)
        {
            Debug.Log("[QuizSystem] 남은 시간이 부족하여 게임 종료");
            StopQuiz();
            GameManager.Instance.ShowGameOver(); // GameManager에 게임오버 호출이 존재한다고 가정
            return;
        }

        currentQuiz = quizLoader.GetNextQuiz();
        if (currentQuiz == null)
        {
            Debug.Log("❗ 더 이상 퀴즈가 없습니다.");
            return;
        }

        string lang = DataManager.Instance.GetLanguageCode();
        string question = currentQuiz.GetLocalizedQuestion(lang);

        Debug.Log($"📘 문제 출제: {question}");

        questionText.text = question;
        option1Text.text = currentQuiz.option1;
        option2Text.text = currentQuiz.option2;

        // === 새로 추가: 유형/난이도 이미지 갱신 ===
        UpdateCategoryAndDifficultyUI(currentQuiz);

        // === 정답 여부를 옵션 오브젝트에 설정 ===
        var option1Collider = option1Object.GetComponent<QuizOptionCollider>();
        var option2Collider = option2Object.GetComponent<QuizOptionCollider>();
        if (option1Collider != null && option2Collider != null)
        {
            if (currentQuiz.correctIndex == 1)
            {
                option1Collider.isCorrect = true;
                option2Collider.isCorrect = false;
            }
            else
            {
                option1Collider.isCorrect = false;
                option2Collider.isCorrect = true;
            }
        }

        float spawnZ = playerTransform.position.z + playerSpeed * quizDuration;
        Vector3 center = new Vector3(0f, option1Object.transform.position.y, spawnZ);

        option1Object.transform.position = center + new Vector3(-0.8f, 0f, 0f);
        option2Object.transform.position = center + new Vector3(0.8f, 0f, 0f);

        option1Object.SetActive(true);
        option2Object.SetActive(true);
        quizCanvas.SetActive(true);

        timeLeft = quizDuration;
        countdownSlider.maxValue = quizDuration;
        countdownSlider.value = quizDuration;
        isQuizActive = true;
        isAnswered = false;
    }

    // === 유형/난이도 이미지 셋업 ===
    void UpdateCategoryAndDifficultyUI(QuizData quiz)
    {
        // category
        if (categoryImage != null)
        {
            Sprite chosen = categoryDefaultSprite;
            string cat = (quiz.category ?? "").ToLower().Trim();

            // 두 체계 모두 지원
            if (cat == "lexical_dyscalculia" || cat == "verbal")
                chosen = categoryVerbalSprite != null ? categoryVerbalSprite : categoryDefaultSprite;
            else if (cat == "practical_dyscalculia" || cat == "practical")
                chosen = categoryPracticalSprite != null ? categoryPracticalSprite : categoryDefaultSprite;
            else if (cat == "arithmetic_dyscalculia" || cat == "arithmetic")
                chosen = categoryArithmeticSprite != null ? categoryArithmeticSprite : categoryDefaultSprite;

            categoryImage.sprite = chosen;
            categoryImage.enabled = (chosen != null);
        }

        // difficulty (quiz.level)
        if (difficultyImage != null)
        {
            Sprite chosen = difficultyDefaultSprite;
            string lvl = (quiz.level ?? "").ToLower().Trim();

            if (lvl == "easy")
                chosen = difficultyEasySprite != null ? difficultyEasySprite : difficultyDefaultSprite;
            else if (lvl == "medium")
                chosen = difficultyMediumSprite != null ? difficultyMediumSprite : difficultyDefaultSprite;
            else if (lvl == "hard")
                chosen = difficultyHardSprite != null ? difficultyHardSprite : difficultyDefaultSprite;

            difficultyImage.sprite = chosen;
            difficultyImage.enabled = (chosen != null);
        }
    }

    public void OnOptionCollision(bool isCorrectOption)
    {
        if (!isQuizActive || isAnswered || isGameOver) return;

        Debug.Log($"🎯 옵션 충돌됨 - 정답 여부: {isCorrectOption}");
        HandleAnswer(isCorrectOption);
    }

    void HandleAnswer(bool isCorrect)
    {
        isAnswered = true;
        isQuizActive = false;

        if (currentQuiz != null)
        {
            string category = (currentQuiz.category ?? "").ToLower().Trim();

            switch (category)
            {
                case "verbal":
                case "lexical_dyscalculia":
                    DataManager.Instance.IncrementVerbalTotal();
                    if (isCorrect) DataManager.Instance.IncrementVerbalCorrect();
                    break;

                case "practical":
                case "practical_dyscalculia":
                    DataManager.Instance.IncrementPracticalTotal();
                    if (isCorrect) DataManager.Instance.IncrementPracticalCorrect();
                    break;

                case "arithmetic":
                case "arithmetic_dyscalculia":
                    DataManager.Instance.IncrementArithmeticTotal();
                    if (isCorrect) DataManager.Instance.IncrementArithmeticCorrect();
                    break;

                default:
                    Debug.LogWarning($"[오류] 알 수 없는 카테고리: {category}");
                    break;
            }

            DataManager.Instance.LogQuizResult(currentQuiz.category, isCorrect);

            if (!isCorrect)
            {
                QuizResultLog log = new QuizResultLog
                {
                    quiz_id = currentQuiz.quiz_id,
                    selectedAnswer = option1Text.text == currentQuiz.correctAnswer ? "0" : "1"
                };
                quizLogs.Add(log);
                Debug.Log("저장된 개수" + quizLogs.Count);
            }

            if (isCorrect)
            {
                Debug.Log("✅ 정답입니다!");
                TimeManager.Instance.AddTime(10f);
                SFXManager.Instance.PlayCorrect();
                ShowPopup(correctPopup);
            }
            else
            {
                Debug.Log("❌ 오답입니다!");
                TimeManager.Instance.SubtractTime(5f);
                SFXManager.Instance.PlayWrong();
                ShowPopup(wrongPopup);
            }

            StartCoroutine(ShowNextQuizAfterDelay());
        }

        IEnumerator ShowNextQuizAfterDelay()
        {
            option1Object.SetActive(false);
            option2Object.SetActive(false);
            quizCanvas.SetActive(false);

            yield return new WaitForSeconds(3f);
            ShowNextQuiz();
        }
    }

    public void StopQuiz()
    {
        isQuizActive = false;
        isGameOver = true;

        if (option1Object != null) option1Object.SetActive(false);
        if (option2Object != null) option2Object.SetActive(false);
        if (quizCanvas != null) quizCanvas.SetActive(false);

        CancelInvoke(nameof(HidePopups));

        // === 추가: 팝업 즉시 숨김 ===
        if (correctPopup != null) correctPopup.SetActive(false);
        if (wrongPopup != null) wrongPopup.SetActive(false);

        Debug.Log("[QuizSystem] 퀴즈 중단 - 오브젝트 비활성화 및 팝업 숨김 완료");
        Debug.Log("퀴즈 저장" + quizLogs.Count + "그리고" + mistakeManager);

        if (mistakeManager != null)
        {
            if (!DataManager.Instance.IsGuest)
            {
                Debug.Log(DataManager.Instance.IsGuest + "로그인 유저입니다. 오답 저장 수행");
                mistakeManager.SaveToFirestore(quizLogs);
            }
            else
            {
                Debug.Log(DataManager.Instance.IsGuest + "게스트 유저입니다. 오답 저장 생략");
                Debug.Log("Guest유저 로컬 저장 합니다.");
                mistakeManager.Save(quizLogs);
            }
        }
        else
        {
            Debug.LogWarning("mistakeManager가 연결되지 않아 저장되지 않았습니다.");
        }
    }

    private void ShowPopup(GameObject popup)
    {
        if (popup == null) return;
        popup.SetActive(true);
        Invoke(nameof(HidePopups), 1.5f);
    }

    private void HidePopups()
    {
        if (correctPopup != null) correctPopup.SetActive(false);
        if (wrongPopup != null) wrongPopup.SetActive(false);
    }

    public void ForceHidePopups()
    {
        if (correctPopup != null) correctPopup.SetActive(false);
        if (wrongPopup != null) wrongPopup.SetActive(false);
        CancelInvoke(nameof(HidePopups));
    }
}
