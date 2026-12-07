using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BossGameManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI questionText;
    public Button option1Button;
    public Button option2Button;
    public Slider healthSlider;

    [Header("Panels")]
    public GameObject quizCanvas;      // 문제/선택지 UI가 들어있는 캔버스 또는 루트 패널
    public GameObject finishPanel;     // 종료 패널
    public Image fadeOverlay;          // 검은색 Image (초기 알파 0으로 설정 권장)
    public GameObject TopPanel;        // 상단 UI 패널

    [Header("Finish Panel UI")]
    public Button continueButton;      // FinishPanel의 Continue 버튼

    [Header("Finish Panel Dance")]
    public Animator finishDanceAnimator;     // FinishPanel에 표시할 3D 캐릭터의 Animator
    public string danceStateName = "Dance";  // 루프 가능한 댄스 상태 이름

    [Header("Settings")]
    public int maxCorrectAnswers = 10;  // 정답을 몇 번 맞추면 종료(=보스 체력)
    private int correctAnswerCount = 0;
    private int totalAnsweredCount = 0;

    [Header("Quiz")]
    public BossGameFirestoreQuizLoader quizLoader;
    private QuizData currentQuiz;
    private float questionStartTime;

    [Header("Feedback Popups")]
    public GameObject correctPopup;
    public GameObject wrongPopup;
    public float popupDuration = 1.5f;

    [Header("Dino Animation")]
    public Animator dinoAnimator;
    public string correctTrigger = "Correct"; // 정답 → pain 모션 (요청 매핑)
    public string wrongTrigger   = "Wrong";   // 오답 → roar 모션 (요청 매핑)
    [Tooltip("정/오답 모션을 즉시 끊고 복귀할 기본 상태")]
    public string idleStateName = "Idle";     // ✅ 새로 추가: 끊을 때 복귀할 상태(없으면 공란)

    [Header("Dino Red Flash (on Correct)")]
    public Color flashColor = new Color(1f, 0.2f, 0.2f, 1f);
    public int flashCount = 3;
    public float flashOnTime = 0.08f;
    public float flashOffTime = 0.08f;

    // ===== 새로 추가: 유형/난이도 표시 =====
    [Header("유형/난이도 표시 (이미지)")]
    public Image categoryImage;          // 유형 아이콘을 표시할 Image
    public Image difficultyImage;        // 난이도 아이콘을 표시할 Image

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

    private readonly List<Renderer> dinoRenderers = new List<Renderer>();
    private MaterialPropertyBlock _mpb; // Start에서 초기화

    private List<BossGameResult> quizResultList = new List<BossGameResult>();
    private Coroutine flashRoutine;

    // ✅ 추가: 중복 입력/중복 진행 방지
    private bool isAnswerLocked = false;
    private Coroutine nextDelayRoutine;

    private void Start()
    {
        _mpb = new MaterialPropertyBlock(); // ✅ UnityException 방지: Start에서 생성

        if (quizLoader == null)
        {
            Debug.LogError("[BossGameManager] 퀴즈 로더가 연결되지 않았습니다.");
            return;
        }

        if (correctPopup != null) correctPopup.SetActive(false);
        if (wrongPopup != null)   wrongPopup.SetActive(false);

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxCorrectAnswers;
            healthSlider.value    = maxCorrectAnswers;
        }

        // 공룡 Animator 자동 찾기(비어있다면)
        if (dinoAnimator == null)
        {
            var dinoObj = GameObject.Find("Dino");
            if (dinoObj != null) dinoAnimator = dinoObj.GetComponentInChildren<Animator>();
        }

        // 공룡 렌더러 수집
        CacheDinoRenderers();

        // FinishPanel/페이드 초기화
        if (finishPanel != null) finishPanel.SetActive(false);
        if (fadeOverlay != null)
        {
            Color c = fadeOverlay.color;
            fadeOverlay.color = new Color(c.r, c.g, c.b, 0f); // 시작은 투명
        }

        if (finishDanceAnimator != null)
            finishDanceAnimator.gameObject.SetActive(false);

        if (continueButton != null)
            continueButton.onClick.AddListener(OnContinueButtonClicked);

        StartCoroutine(WaitForQuizLoadAndStart());
    }

    private void CacheDinoRenderers()
    {
        dinoRenderers.Clear();
        if (dinoAnimator == null) return;

        var smr = dinoAnimator.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        var mr  = dinoAnimator.GetComponentsInChildren<MeshRenderer>(true);
        dinoRenderers.AddRange(smr);
        dinoRenderers.AddRange(mr);
    }

    private IEnumerator WaitForQuizLoadAndStart()
    {
        float timeout = 10f;
        float timer = 0f;

        while (!quizLoader.IsQuizLoadCompleted && timer < timeout)
        {
            yield return new WaitForSeconds(0.2f);
            timer += 0.2f;
        }

        if (!quizLoader.IsQuizLoadCompleted)
        {
            Debug.LogError("[BossGameManager] 퀴즈 데이터를 로딩하지 못했습니다.");
            yield break;
        }

        if (quizLoader.loadedQuizzes.Count == 0)
        {
            Debug.LogError("[BossGameManager] 로드된 퀴즈가 없습니다.");
            SceneManager.LoadScene("MainMenu");
            yield break;
        }

        ShowNextQuiz();
    }

    void ShowNextQuiz()
    {
        // ✅ 다음 문제로 넘어가기 전에 모든 피드백/모션 깔끔히 정리
        InterruptAllFeedback();

        currentQuiz = quizLoader.GetNextQuiz();

        if (currentQuiz == null)
        {
            // 더 이상 문제가 없으면 종료 시퀀스
            if (nextDelayRoutine != null) { StopCoroutine(nextDelayRoutine); nextDelayRoutine = null; }
            StartCoroutine(HandleFinishSequence());
            return;
        }

        string langCode = DataManager.Instance.GetLanguageCode();
        string question = currentQuiz.GetLocalizedQuestion(langCode);
        if (string.IsNullOrEmpty(question))
        {
            // 비정상 데이터면 스킵 후 다음 문제 시도
            ShowNextQuiz();
            return;
        }

        // UI 요소 null 체크
        if (questionText == null || option1Button == null || option2Button == null)
        {
            Debug.LogError("[BossGameManager] UI 요소가 제대로 연결되지 않았습니다.");
            return;
        }
        var option1Text = option1Button.GetComponentInChildren<TextMeshProUGUI>();
        var option2Text = option2Button.GetComponentInChildren<TextMeshProUGUI>();
        if (option1Text == null || option2Text == null)
        {
            Debug.LogError("[BossGameManager] 버튼에 TextMeshProUGUI가 없습니다.");
            return;
        }

        // 텍스트 설정
        questionText.text = question;
        option1Text.text = currentQuiz.option1;
        option2Text.text = currentQuiz.option2;

        // === 유형/난이도 이미지 갱신 ===
        UpdateCategoryAndDifficultyUI(currentQuiz);

        questionStartTime = Time.time;

        // 리스너 초기화 및 재등록
        option1Button.onClick.RemoveAllListeners();
        option2Button.onClick.RemoveAllListeners();
        option1Button.onClick.AddListener(() => OnOptionSelected(1));
        option2Button.onClick.AddListener(() => OnOptionSelected(2));

        // 입력 허용
        isAnswerLocked = false;
        SetButtonsInteractable(true);

        // 퀴즈 UI 활성 보장
        if (quizCanvas != null) quizCanvas.SetActive(true);
        if (TopPanel  != null) TopPanel.SetActive(true);
    }

    // === 유형/난이도 이미지 셋업 ===
    void UpdateCategoryAndDifficultyUI(QuizData quiz)
    {
        // category
        if (categoryImage != null)
        {
            Sprite chosen = categoryDefaultSprite;
            string cat = (quiz.category ?? "").ToLower().Trim();

            if (cat == "lexical_dyscalculia" || cat == "verbal")
                chosen = categoryVerbalSprite ? categoryVerbalSprite : categoryDefaultSprite;
            else if (cat == "practical_dyscalculia" || cat == "practical")
                chosen = categoryPracticalSprite ? categoryPracticalSprite : categoryDefaultSprite;
            else if (cat == "arithmetic_dyscalculia" || cat == "arithmetic")
                chosen = categoryArithmeticSprite ? categoryArithmeticSprite : categoryDefaultSprite;

            categoryImage.sprite = chosen;
            categoryImage.enabled = (chosen != null);
        }

        // difficulty (quiz.level)
        if (difficultyImage != null)
        {
            Sprite chosen = difficultyDefaultSprite;
            string lvl = (quiz.level ?? "").ToLower().Trim();

            if (lvl == "easy")
                chosen = difficultyEasySprite ? difficultyEasySprite : difficultyDefaultSprite;
            else if (lvl == "medium")
                chosen = difficultyMediumSprite ? difficultyMediumSprite : difficultyDefaultSprite;
            else if (lvl == "hard")
                chosen = difficultyHardSprite ? difficultyHardSprite : difficultyDefaultSprite;

            difficultyImage.sprite = chosen;
            difficultyImage.enabled = (chosen != null);
        }
    }

    void OnOptionSelected(int selectedIndex)
    {
        // ✅ 중복 입력 방지
        if (isAnswerLocked) return;
        isAnswerLocked = true;
        SetButtonsInteractable(false);

        float responseTime = Time.time - questionStartTime;
        bool isCorrect = (selectedIndex == currentQuiz.correctIndex);

        // ✅ 이전 피드백 즉시 중단(코루틴/트리거/플래시)
        InterruptAllFeedback();

        if (isCorrect)
        {
            correctAnswerCount++;

            // 체력은 정답일 때만 감소
            if (healthSlider != null)
                healthSlider.value = Mathf.Clamp(maxCorrectAnswers - correctAnswerCount, 0, maxCorrectAnswers);

            SFXManager.Instance?.PlayCorrect();
            ShowPopup(correctPopup);
            SetDinoTrigger(correctTrigger);

            // 정답(=보스가 맞음) 시 빨간 플래시
            StartDinoFlash();
        }
        else
        {
            // 오답일 때는 체력 변화 없음
            SFXManager.Instance?.PlayWrong();
            ShowPopup(wrongPopup);
            SetDinoTrigger(wrongTrigger);
        }

        totalAnsweredCount++;

        quizResultList.Add(new BossGameResult
        {
            quiz_id = currentQuiz.quiz_id,
            selected_index = selectedIndex,
            correct = isCorrect,
            response_time = responseTime
        });

        if (correctAnswerCount >= maxCorrectAnswers)
        {
            if (nextDelayRoutine != null) { StopCoroutine(nextDelayRoutine); nextDelayRoutine = null; }
            nextDelayRoutine = StartCoroutine(HandleFinishSequence());
        }
        else
        {
            if (nextDelayRoutine != null) { StopCoroutine(nextDelayRoutine); nextDelayRoutine = null; }
            nextDelayRoutine = StartCoroutine(NextAfterDelay());
        }
    }

    IEnumerator NextAfterDelay()
    {
        yield return new WaitForSeconds(popupDuration);
        HidePopups();
        ShowNextQuiz();
    }

    /// <summary>
    /// 종료 시퀀스:
    /// 1) 퀴즈캔버스/TopPanel 비활성화
    /// 2) 페이드 (0% → 100% → 0%)
    /// 3) FinishPanel 활성화 + 3D 캐릭터 Dance 시작
    /// 4) 결과 업로드(EndGame)
    /// </summary>
    IEnumerator HandleFinishSequence()
    {
        yield return new WaitForSeconds(popupDuration);
        HidePopups();

        if (quizCanvas != null) quizCanvas.SetActive(false);
        if (TopPanel  != null) TopPanel.SetActive(false);

        if (fadeOverlay != null)
        {
            yield return StartCoroutine(Fade(0f, 1f, 1.0f));
            yield return StartCoroutine(Fade(1f, 0f, 1.0f));
        }

        if (finishPanel != null) finishPanel.SetActive(true);
        StartDanceLoop();

        EndGame();
    }

    IEnumerator Fade(float from, float to, float duration)
    {
        float t = 0f;
        Color baseColor = fadeOverlay.color;
        while (t < duration)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(from, to, t / duration);
            fadeOverlay.color = new Color(baseColor.r, baseColor.g, baseColor.b, a);
            yield return null;
        }
        fadeOverlay.color = new Color(baseColor.r, baseColor.g, baseColor.b, to);
    }

    void StartDanceLoop()
    {
        if (finishDanceAnimator == null) return;

        finishDanceAnimator.gameObject.SetActive(true);

        if (!string.IsNullOrEmpty(danceStateName))
        {
            finishDanceAnimator.speed = 1f;
            finishDanceAnimator.Play(danceStateName, 0, 0f);
        }
    }

    void StopDanceLoop()
    {
        if (finishDanceAnimator == null) return;
        finishDanceAnimator.gameObject.SetActive(false);
    }

    void EndGame()
    {
        BossGameResultData resultData = new BossGameResultData
        {
            user_id = DataManager.Instance.GetUserId(),
            language = DataManager.Instance.GetLanguageCode(),
            play_time_ms = (int)(Time.timeSinceLevelLoad * 1000),
            timestamp = DateTime.Now,
            results = quizResultList
        };

        if (!DataManager.Instance.IsGuest)
            FirestoreUploader.Instance.UploadBossGameResult(resultData);
    }

    private void ShowPopup(GameObject popup)
    {
        if (popup == null) return;
        HidePopups();
        popup.SetActive(true);
    }

    private void HidePopups()
    {
        if (correctPopup != null) correctPopup.SetActive(false);
        if (wrongPopup   != null) wrongPopup.SetActive(false);
    }

    private void SetDinoTrigger(string triggerName)
    {
        if (dinoAnimator == null || string.IsNullOrEmpty(triggerName)) return;

        dinoAnimator.ResetTrigger(correctTrigger);
        dinoAnimator.ResetTrigger(wrongTrigger);
        dinoAnimator.SetTrigger(triggerName);
    }

    private void OnContinueButtonClicked()
    {
        Debug.Log("[BossGameManager] Continue 버튼 클릭 - AnalysisScene 이동");
        StopDanceLoop();

        // ✅ Deprecated API 교체 사용
        AnalysisSceneLoader loader = FindFirstObjectByType<AnalysisSceneLoader>();
        if (loader != null)
        {
            loader.OnClickLoadAnalysisScene();
        }
        else
        {
            Debug.LogError("[BossGameManager] AnalysisSceneLoader를 찾을 수 없습니다.");
        }
    }

    // ======================
    // 빨간색 깜빡임 구현부 (정답 시)
    // ======================
    void StartDinoFlash()
    {
        if (dinoRenderers.Count == 0) return;

        if (flashRoutine != null)
            StopCoroutine(flashRoutine);

        flashRoutine = StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        for (int i = 0; i < flashCount; i++)
        {
            ApplyFlashColor(flashColor);
            yield return new WaitForSeconds(flashOnTime);

            ClearFlashColor();
            yield return new WaitForSeconds(flashOffTime);
        }

        ClearFlashColor();
        flashRoutine = null;
    }

    void ApplyFlashColor(Color c)
    {
        foreach (var r in dinoRenderers)
        {
            if (r == null) continue;

            _mpb.Clear();
            // 파이프라인별 컬러명 대응(URP: _BaseColor, Built-in: _Color)
            _mpb.SetColor("_BaseColor", c);
            _mpb.SetColor("_Color", c);
            r.SetPropertyBlock(_mpb);
        }
    }

    void ClearFlashColor()
    {
        foreach (var r in dinoRenderers)
        {
            if (r == null) continue;

            _mpb.Clear();
            r.SetPropertyBlock(_mpb); // 빈 블록으로 오버라이드 제거
        }
    }

    // ===========
    // 유틸들
    // ===========
    // ✅ 현재 표시 중인 피드백/모션 즉시 종료(밀림 방지의 핵심)
    void InterruptAllFeedback()
    {
        // 팝업 끄기
        HidePopups();

        // 플래시 코루틴 정지 + 컬러 원복
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
            flashRoutine = null;
        }
        ClearFlashColor();

        // 애니메이터 트리거 초기화 + Idle로 강제 복귀(있으면)
        if (dinoAnimator != null)
        {
            dinoAnimator.ResetTrigger(correctTrigger);
            dinoAnimator.ResetTrigger(wrongTrigger);

            if (!string.IsNullOrEmpty(idleStateName))
            {
                // 현재 재생 중인 상태를 즉시 덮어써 밀림 차단
                dinoAnimator.CrossFade(idleStateName, 0.05f, 0, 0f);
                dinoAnimator.Update(0f); // 즉시 반영
            }
        }
    }

    void SetButtonsInteractable(bool v)
    {
        if (option1Button != null) option1Button.interactable = v;
        if (option2Button != null) option2Button.interactable = v;
    }
}
