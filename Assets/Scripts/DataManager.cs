using UnityEngine;
using Firebase.Firestore;
using Firebase.Auth;
using System.Collections.Generic;
using System.Threading.Tasks;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance;

    public string UserId { get; private set; }
    public string Username { get; private set; }
    public int Level { get; private set; } = 30;   // 기본 레벨 30으로 변경
    public int TotalScore { get; private set; } = 0;
    public bool IsGuest { get; private set; } = false;

    public bool IsUserDataLoaded { get; private set; } = false; // 데이터 로드 완료 플래그 추가

    public List<string> SolvedQuizIds = new List<string>();
    public Dictionary<string, int> totalByType = new Dictionary<string, int>();
    public Dictionary<string, int> correctByType = new Dictionary<string, int>();

    private FirebaseFirestore db;
    private FirebaseAuth auth;

    private bool isGuest = true;
    private string userId = "";

    private string languageCode = "en_US";

    private float gamePlayDuration = 0f;

    private List<GameResultData> analysisResults = new List<GameResultData>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        db = FirebaseFirestore.DefaultInstance;
        auth = FirebaseAuth.DefaultInstance;
    }

    public void SetGuestMode(bool isGuest)
    {
        IsGuest = isGuest;
        this.isGuest = isGuest;
    }

    public void SetUserId(string userId)
    {
        UserId = userId;
        this.userId = userId;
    }

    public void SetGamePlayDuration(float duration)
    {
        gamePlayDuration = duration;
    }

    public float GetGamePlayDuration()
    {
        return gamePlayDuration;
    }

    public int GetPlayTimeInSeconds()
    {
        return Mathf.RoundToInt(gamePlayDuration);
    }

    public async Task LoadUserData()
    {
        IsUserDataLoaded = false;

        FirebaseUser user = auth.CurrentUser;
        if (user == null)
        {
            Debug.LogError("유저 인증 정보 없음");
            return;
        }

        UserId = user.UserId;
        DocumentReference docRef = db.Collection("users").Document(UserId);
        DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();

        if (snapshot.Exists)
        {
            if (snapshot.TryGetValue("username", out string name)) Username = name;
            if (snapshot.TryGetValue("level", out int level)) Level = level; 
            else Level = 30; // level 필드 없으면 기본값 30
            if (snapshot.TryGetValue("total_score", out int score)) TotalScore = score;
            if (snapshot.TryGetValue("is_guest", out bool isGuest)) IsGuest = isGuest;
            if (snapshot.TryGetValue("language", out string langCode)) {
                SetLanguageCode(langCode);
                Debug.Log($"[DataManager] 언어 설정 로드됨: {langCode}");
            }

            Debug.Log($"[DataManager] 유저 정보 불러옴: {Username} (Level {Level})");
        }
        else
        {
            Debug.LogWarning("Firestore에 유저 문서가 없음 → 신규 유저 기본값 적용");
            Level = 30;
        }

        IsUserDataLoaded = true;
        Debug.Log("[DataManager] 사용자 데이터 로드 완료");
    }

    public void LogSolvedQuiz(string quizId)
    {
        if (!SolvedQuizIds.Contains(quizId))
            SolvedQuizIds.Add(quizId);
    }

    public void ResetQuizLog()
    {
        SolvedQuizIds.Clear();
    }

    public void UpdateLevel(int correctRate)
    {
        if (correctRate < 30 && Level > 1)
            Level--;
        else if (correctRate >= 80 && Level < 70)
            Level++;

        Debug.Log($"[DataManager] 레벨 갱신됨: {Level}");
    }

    public async Task SaveLevelToFirestore()
    {
        if (string.IsNullOrEmpty(UserId)) return;

        await db.Collection("users").Document(UserId).UpdateAsync(new Dictionary<string, object>
        {
            { "level", Level }
        });
    }

    public void LogQuizResult(string type, bool isCorrect)
    {
        if (!totalByType.ContainsKey(type))
            totalByType[type] = 0;
        if (!correctByType.ContainsKey(type))
            correctByType[type] = 0;

        totalByType[type] += 1;
        if (isCorrect)
            correctByType[type] += 1;
    }

    public void ResetQuizStats()
    {
        totalByType.Clear();
        correctByType.Clear();
    }

    public int GetUserLevel() => Level;

    public void SetLanguageCode(string lang)
    {
        languageCode = lang;
        PlayerPrefs.SetString("language", lang);
        Debug.Log("언어 설정 저장됨: " + lang);
    }

    public string GetLanguageCode()
    {
        if (string.IsNullOrEmpty(languageCode))
        {
            languageCode = PlayerPrefs.GetString("language", "en_US");
        }
        return languageCode;
    }

    public bool GetIsGuest() => isGuest;
    public string GetUserId() => userId;

    public int GetVerbalTotalCount() => totalByType.ContainsKey("verbal") ? totalByType["verbal"] : 0;
    public int GetVerbalCorrectCount() => correctByType.ContainsKey("verbal") ? correctByType["verbal"] : 0;

    public int GetPracticalTotalCount() => totalByType.ContainsKey("practical") ? totalByType["practical"] : 0;
    public int GetPracticalCorrectCount() => correctByType.ContainsKey("practical") ? correctByType["practical"] : 0;

    public int GetArithmeticTotalCount() => totalByType.ContainsKey("arithmetic") ? totalByType["arithmetic"] : 0;
    public int GetArithmeticCorrectCount() => correctByType.ContainsKey("arithmetic") ? correctByType["arithmetic"] : 0;

    public int GetUserScore()
    {
        int score = 0;
        foreach (var entry in correctByType)
        {
            score += entry.Value * 10; // 정답 1개당 10점
        }
        return score;
    }

    public int GetTotalCount(string category)
    {
        return totalByType.ContainsKey(category) ? totalByType[category] : 0;
    }

    public int GetCorrectCount(string category)
    {
        return correctByType.ContainsKey(category) ? correctByType[category] : 0;
    }

    public void IncrementVerbalTotal()
    {
        if (totalByType.ContainsKey("verbal"))
            totalByType["verbal"]++;
        else
            totalByType["verbal"] = 1;
    }

    public void IncrementVerbalCorrect()
    {
        if (correctByType.ContainsKey("verbal"))
            correctByType["verbal"]++;
        else
            correctByType["verbal"] = 1;
    }

    public void IncrementPracticalTotal()
    {
        if (totalByType.ContainsKey("practical"))
            totalByType["practical"]++;
        else
            totalByType["practical"] = 1;
    }

    public void IncrementPracticalCorrect()
    {
        if (correctByType.ContainsKey("practical"))
            correctByType["practical"]++;
        else
            correctByType["practical"] = 1;
    }

    public void IncrementArithmeticTotal()
    {
        if (totalByType.ContainsKey("arithmetic"))
            totalByType["arithmetic"]++;
        else
            totalByType["arithmetic"] = 1;
    }

    public void IncrementArithmeticCorrect()
    {
        if (correctByType.ContainsKey("arithmetic"))
            correctByType["arithmetic"]++;
        else
            correctByType["arithmetic"] = 1;
    }

    public void SetAnalysisResults(List<GameResultData> results)
    {
        analysisResults = results;
    }

    public List<GameResultData> GetAnalysisResults()
    {
        return analysisResults;
    }
}
