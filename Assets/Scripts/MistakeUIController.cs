using Firebase.Auth;
using Firebase.Firestore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;      // ← 제목 이미지용
using TMPro;

public class MistakeUIController : MonoBehaviour
{
    [Header("오답노트 UI")]
    public GameObject mistakeNotebookPanel;
    [SerializeField] private MistakeNoteItem mistakeNoteItem;

    [Header("제목 이미지 (언어별)")]
    public Image titleImage;           // 캔버스의 제목 Image
    public Sprite title_koKR;          // ko-KR
    public Sprite title_enUS;          // en-US
    public Sprite title_enUK;          // en-UK
    public Sprite title_deDE;          // de-DE
    public Sprite title_fallback;      // 기본(없을 때)

    private List<QuizData> allQuizzes = new List<QuizData>();
    private List<(QuizData quiz, string selected, string correct)> mistakeList = new();
    private int currentIndex = 0;

    void Start()
    {
        if (mistakeNotebookPanel != null)
            mistakeNotebookPanel.SetActive(false);
    }

    public void OpenMistakeNotebook()
    {
        if (mistakeNotebookPanel != null)
        {
            mistakeNotebookPanel.SetActive(true);
            UpdateTitleImage();                // ← 열릴 때 언어에 맞는 제목 이미지 세팅
            _ = GetMistakeItemAndQuizzesAsync();
        }
    }

    public void CloseMistakeNotebook()
    {
        if (mistakeNotebookPanel != null)
            mistakeNotebookPanel.SetActive(false);
    }

    private void UpdateTitleImage()
    {
        if (titleImage == null) return;

        string code = (DataManager.Instance != null ? DataManager.Instance.GetLanguageCode() : "en-US")
                      .Replace('_', '-'); // en_US → en-US

        Sprite pick = title_fallback;
        switch (code)
        {
            case "ko-KR": pick = title_koKR ? title_koKR : title_fallback; break;
            case "en-US": pick = title_enUS ? title_enUS : title_fallback; break;
            case "en-UK": pick = title_enUK ? title_enUK : title_fallback; break;
            case "de-DE": pick = title_deDE ? title_deDE : title_fallback; break;
            default:      pick = title_fallback; break;
        }

        titleImage.sprite = pick;
        titleImage.enabled = (pick != null);
        titleImage.SetAllDirty();
    }

    private async Task GetMistakeItemAndQuizzesAsync()
    {
        await LoadAllQuizzesFromFirestore();

        Debug.Log($"[오답노트] 게스트 모드 여부: {DataManager.Instance.IsGuest}");

        List<QuizResultLog> logs = DataManager.Instance.IsGuest
            ? LoadLocalMistakes()
            : await LoadMistakesFromFirestoreSimple();

        Debug.Log($"[오답노트] 불러온 오답 로그 개수: {logs.Count}");

        ShowMatchedMistakes(logs);
    }

    private async Task LoadAllQuizzesFromFirestore()
    {
        var db = FirebaseFirestore.DefaultInstance;

        try
        {
            var snapshot = await db.Collection("quizzes").GetSnapshotAsync();
            allQuizzes.Clear();

            foreach (var doc in snapshot.Documents)
            {
                var data = doc.ToDictionary();
                var quiz = new QuizData
                {
                    quiz_id = doc.Id,
                    question_ko_KR = data.ContainsKey("question_ko_KR") ? data["question_ko_KR"].ToString() : "",
                    question_en_US = data.ContainsKey("question_en_US") ? data["question_en_US"].ToString() : "",
                    question_en_UK = data.ContainsKey("question_en_UK") ? data["question_en_UK"].ToString() : "",
                    question_de_DE = data.ContainsKey("question_de_DE") ? data["question_de_DE"].ToString() : "",
                    option1 = data.ContainsKey("option1") ? data["option1"].ToString() : "",
                    option2 = data.ContainsKey("option2") ? data["option2"].ToString() : "",
                    correctIndex = data.ContainsKey("correctIndex") ? int.Parse(data["correctIndex"].ToString()) : 0,
                    category = data.ContainsKey("category") ? data["category"].ToString() : "",
                    level = data.ContainsKey("level") ? data["level"].ToString() : ""
                };
                allQuizzes.Add(quiz);
            }

            Debug.Log($"[오답노트] 총 {allQuizzes.Count}개의 퀴즈를 불러왔습니다.");
        }
        catch (Exception ex)
        {
            Debug.LogError("[오답노트] 퀴즈 로딩 실패: " + ex.Message);
        }
    }

    public List<QuizResultLog> LoadLocalMistakes()
    {
        string path = Application.persistentDataPath + "/quiz_results.json";
        if (!File.Exists(path))
        {
            Debug.LogWarning("[오답노트] 로컬 오답 파일이 존재하지 않습니다.");
            return new List<QuizResultLog>();
        }

        try
        {
            string json = File.ReadAllText(path);
            var wrapper = JsonUtility.FromJson<QuizResultWrapper>(json);
            return wrapper.results ?? new List<QuizResultLog>();
        }
        catch (Exception e)
        {
            Debug.LogError("[오답노트] 로컬 오답 로딩 실패: " + e.Message);
            return new List<QuizResultLog>();
        }
    }

    public async Task<List<QuizResultLog>> LoadMistakesFromFirestoreSimple()
    {
        var user = FirebaseAuth.DefaultInstance.CurrentUser;
        if (user == null)
        {
            Debug.LogWarning("[오답노트] 로그인 유저가 존재하지 않습니다.");
            return new List<QuizResultLog>();
        }

        var doc = FirebaseFirestore.DefaultInstance.Collection("mistakes").Document(user.UserId);
        var snapshot = await doc.GetSnapshotAsync();

        if (!snapshot.Exists)
        {
            Debug.LogWarning("[오답노트] Firestore에 해당 유저의 오답 문서가 없습니다.");
            return new List<QuizResultLog>();
        }

        if (!snapshot.ContainsField("logs"))
        {
            Debug.LogWarning("[오답노트] 'logs' 필드가 Firestore 문서에 없습니다.");
            return new List<QuizResultLog>();
        }

        var rawLogs = snapshot.GetValue<List<object>>("logs");
        var resultLogs = new List<QuizResultLog>();

        foreach (var log in rawLogs)
        {
            if (log is Dictionary<string, object> dict &&
                dict.ContainsKey("quiz_id") &&
                dict.ContainsKey("selected_answer"))
            {
                resultLogs.Add(new QuizResultLog
                {
                    quiz_id = dict["quiz_id"].ToString(),
                    selectedAnswer = dict["selected_answer"].ToString()
                });
            }
        }

        return resultLogs;
    }

    public void ShowMatchedMistakes(List<QuizResultLog> logs)
    {
        mistakeList.Clear();
        int matchCount = 0;

        foreach (var log in logs)
        {
            var matchedQuiz = allQuizzes.FirstOrDefault(q => q.quiz_id == log.quiz_id);
            if (matchedQuiz == null)
            {
                Debug.LogWarning($"[오답노트] 퀴즈 ID {log.quiz_id} 에 해당하는 퀴즈를 찾을 수 없습니다.");
                continue;
            }

            string correctAnswer = matchedQuiz.correctIndex == 1 ? matchedQuiz.option1 : matchedQuiz.option2;
            string selectedAnswer = matchedQuiz.correctIndex == 1 ? matchedQuiz.option2 : matchedQuiz.option1;

            mistakeList.Add((matchedQuiz, selectedAnswer, correctAnswer));
            matchCount++;
        }

        Debug.Log($"[오답노트] 총 {matchCount}개의 오답 항목이 매칭되었습니다.");
        currentIndex = 0;
        ShowCurrentMistake();
    }

    private void ShowCurrentMistake()
    {
        if (mistakeList.Count == 0)
        {
            Debug.LogWarning("[오답노트] 표시할 오답이 없습니다.");
            return;
        }

        if (mistakeNoteItem == null)
        {
            Debug.LogError("[오답노트] mistakeNoteItem 프리팹이 비어 있습니다.");
            return;
        }

        var (quiz, selected, correct) = mistakeList[currentIndex];

        // ✅ QuizData의 GetLocalizedQuestion 사용 (하이픈/언더스코어 모두 처리)
        string langCode = DataManager.Instance.GetLanguageCode(); // ex) ko-KR, en_US
        string question = quiz.GetLocalizedQuestion(langCode);

        mistakeNoteItem.Setup(question, selected, correct);
    }

    public void OnNextMistake()
    {
        if (currentIndex < mistakeList.Count - 1)
        {
            currentIndex++;
            ShowCurrentMistake();
        }
    }

    public void OnPrevMistake()
    {
        if (currentIndex > 0)
        {
            currentIndex--;
            ShowCurrentMistake();
        }
    }
}
