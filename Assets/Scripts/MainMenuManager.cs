using UnityEngine;
using UnityEngine.SceneManagement;
using Firebase.Firestore;
using System.Threading.Tasks;

public class MainMenuManager : MonoBehaviour
{
    public GameObject mainMenuPanel;         // 메인 메뉴 패널
    public GameObject optionsPanel;          // 옵션 패널
    public GameObject mobileExitNoticePanel; // 모바일 종료 안내창
    public GameObject PlayButton;
    public GameObject GapCheckButton;

    private bool isLoading = false;
    private FirebaseFirestore db;

    async void Start()
    {
        // 기본 UI 상태
        if (GapCheckButton != null) GapCheckButton.SetActive(false);

        // 사용자 데이터 선 로드
        if (!DataManager.Instance.IsUserDataLoaded)
        {
            await DataManager.Instance.LoadUserData();
        }
        db = FirebaseFirestore.DefaultInstance;

        // 유저 데이터가 로드된 이후에만 갭체크 판단
        if (DataManager.Instance.IsUserDataLoaded)
        {
            isGapCheck();
        }
        else
        {
            Debug.LogWarning("[MainMenuManager] 사용자 데이터 로드 실패 - isGapCheck 실행 중단");
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu")
        {
            isGapCheck();
        }
    }

    public async void OnStartButton()
    {
        if (isLoading) return;
        isLoading = true;

        SFXManager.Instance?.PlayClick();

        if (!DataManager.Instance.IsUserDataLoaded)
        {
            Debug.Log("[MainMenuManager] 사용자 데이터 로드 대기 중...");
            await DataManager.Instance.LoadUserData();
        }

        if (DataManager.Instance.IsUserDataLoaded)
        {
            Debug.Log($"[MainMenuManager] 데이터 로드 완료 - 레벨: {DataManager.Instance.Level}");
            SceneManager.LoadScene("GameScene");
        }
        else
        {
            Debug.LogError("[MainMenuManager] 사용자 데이터 로드 실패 - 게임 시작 중단");
        }

        isLoading = false;
    }

    public async void OnGapCheckButton()
    {
        if (isLoading) return;
        isLoading = true;

        SFXManager.Instance?.PlayClick();

        if (!DataManager.Instance.IsUserDataLoaded)
        {
            Debug.Log("[MainMenuManager] 사용자 데이터 로드 대기 중...");
            await DataManager.Instance.LoadUserData();
        }

        if (DataManager.Instance.IsUserDataLoaded)
        {
            Debug.Log($"[MainMenuManager] 데이터 로드 완료 - 레벨: {DataManager.Instance.Level}");
            SceneManager.LoadScene("BossGame");
        }
        else
        {
            Debug.LogError("[MainMenuManager] 사용자 데이터 로드 실패 - 보스게임 시작 중단");
        }

        isLoading = false;
    }

    public void OnOptionsButton()
    {
        SFXManager.Instance?.PlayClick();
        if (optionsPanel != null) optionsPanel.SetActive(true);
    }

    public void OnBackButton()
    {
        SFXManager.Instance?.PlayClick();
        if (optionsPanel != null) optionsPanel.SetActive(false);
    }

    public void OnExitButton()
    {
        SFXManager.Instance?.PlayClick();
#if UNITY_ANDROID || UNITY_IOS
        if (mobileExitNoticePanel != null) mobileExitNoticePanel.SetActive(true);
#else
        Application.Quit();
#endif
    }

    public void CloseExitNotice()
    {
        SFXManager.Instance?.PlayClick();
        if (mobileExitNoticePanel != null) mobileExitNoticePanel.SetActive(false);
    }

    /// <summary>
    /// 갭체크(보스게임) 버튼 노출 판단:
    /// - 처음(일반=0, 보스=0)에는 보스 1회 허용
    /// - 이후엔 "일반 10판당 보스 1회"만 허용(연속 실행 방지)
    /// </summary>
    public async void isGapCheck()
    {
        string userId = DataManager.Instance.GetUserId();
        if (string.IsNullOrEmpty(userId))
        {
            Debug.LogWarning("[isGapCheck] User ID가 비어있습니다.");
            return;
        }

        db = FirebaseFirestore.DefaultInstance;

        try
        {
            // 일반/보스 전적 동시 조회
            var gameTask = db.Collection("game_results")
                .WhereEqualTo("user_id", userId)
                .GetSnapshotAsync();

            var bossTask = db.Collection("boss_results")
                .WhereEqualTo("user_id", userId)
                .GetSnapshotAsync();

            await Task.WhenAll(gameTask, bossTask);

            int gameCount = gameTask.Result.Count;
            int bossCount = bossTask.Result.Count;

            Debug.Log($"[isGapCheck] user={userId}, game={gameCount}, boss={bossCount}");

            bool needBoss =
                (gameCount == 0 && bossCount == 0) ||     // 첫 진입 보스 1회 허용
                ((gameCount / 10) > bossCount);           // 일반 10판당 보스 1회

            if (needBoss)
            {
                Debug.Log("[isGapCheck] 보스게임 차례 → GapCheck 버튼 ON");
                if (PlayButton != null) PlayButton.SetActive(false);
                if (GapCheckButton != null) GapCheckButton.SetActive(true);
            }
            else
            {
                Debug.Log("[isGapCheck] 일반게임 차례 → Play 버튼 ON");
                if (GapCheckButton != null) GapCheckButton.SetActive(false);
                if (PlayButton != null) PlayButton.SetActive(true);
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[isGapCheck] Firestore 쿼리 실패: {ex.Message}");
            // 실패 시 기본: 일반 게임 버튼 노출
            if (GapCheckButton != null) GapCheckButton.SetActive(false);
            if (PlayButton != null) PlayButton.SetActive(true);
        }
    }
}
