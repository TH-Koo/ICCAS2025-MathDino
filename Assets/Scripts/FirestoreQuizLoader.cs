using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Firebase.Firestore;

public class FirestoreQuizLoader : MonoBehaviour
{
    public static FirestoreQuizLoader Instance { get; private set; }

    private FirebaseFirestore db;
    public List<QuizData> LoadedQuizzes { get; private set; } = new List<QuizData>();
    public bool IsQuizLoadCompleted { get; private set; } = false;

    private int currentQuizIndex = 0;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }

        db = FirebaseFirestore.DefaultInstance;
    }

    public async Task LoadQuizDataAsync(int level, string langCode)
    {
        IsQuizLoadCompleted = false;
        LoadedQuizzes.Clear();
        currentQuizIndex = 0;

        string firestoreLangCode = (string.IsNullOrEmpty(langCode) ? "en-US" : langCode).Replace("-", "_");

        Query query = db.Collection("quizzes");
        QuerySnapshot snapshot = await query.GetSnapshotAsync();

        foreach (DocumentSnapshot document in snapshot.Documents)
        {
            if (!document.Exists) continue;

            Dictionary<string, object> data = document.ToDictionary();
            QuizData quiz = new QuizData();

            quiz.quiz_id = document.Id;
            quiz.option1 = data.ContainsKey("option1") ? data["option1"].ToString() : "";
            quiz.option2 = data.ContainsKey("option2") ? data["option2"].ToString() : "";
            quiz.correctIndex = data.ContainsKey("correctIndex") ? int.Parse(data["correctIndex"].ToString()) : 1;
            quiz.answer = data.ContainsKey("answer") ? data["answer"].ToString() : "";
            quiz.category = data.ContainsKey("category") ? data["category"].ToString() : "";
            quiz.level = data.ContainsKey("level") ? data["level"].ToString() : "";

            string localizedField = $"question_{firestoreLangCode}";
            if (data.ContainsKey(localizedField))
            {
                quiz.localizedQuestion = data[localizedField].ToString();
            }
            else if (data.ContainsKey("question_en_US"))
            {
                quiz.localizedQuestion = data["question_en_US"].ToString();
            }
            else
            {
                quiz.localizedQuestion = "No Question Available";
                Debug.LogWarning($"[FirestoreQuizLoader] 질문 언어 필드 없음: {localizedField} (quiz_id={quiz.quiz_id})");
            }

            LoadedQuizzes.Add(quiz);
        }

        LoadedQuizzes = SelectQuizzesByLevel(level, LoadedQuizzes);
        IsQuizLoadCompleted = true;

        Debug.Log($"[FirestoreQuizLoader] 퀴즈 로드 완료 - 총 {LoadedQuizzes.Count}개 (level={level}, lang={firestoreLangCode})");
    }

    public QuizData GetNextQuiz()
    {
        if (LoadedQuizzes == null || LoadedQuizzes.Count == 0)
            return null;
        if (currentQuizIndex >= LoadedQuizzes.Count)
            return null;

        return LoadedQuizzes[currentQuizIndex++];
    }

    private List<QuizData> SelectQuizzesByLevel(int level, List<QuizData> all)
    {
        List<QuizData> easy = all.FindAll(q => q.level == "easy");
        List<QuizData> medium = all.FindAll(q => q.level == "medium");
        List<QuizData> hard = all.FindAll(q => q.level == "hard");

        int e = 0, m = 0, h = 0;
        if (level <= 5) { e = 10; }
        else if (level <= 8) { e = 9; m = 1; }
        else if (level <= 11) { e = 8; m = 2; }
        else if (level <= 14) { e = 7; m = 3; }
        else if (level <= 17) { e = 6; m = 4; }
        else if (level <= 20) { e = 5; m = 5; }
        else if (level <= 24) { e = 4; m = 6; }
        else if (level <= 27) { e = 3; m = 7; }
        else if (level <= 31) { e = 2; m = 8; }
        else if (level <= 34) { e = 1; m = 9; }
        else if (level <= 37) { m = 10; }
        else if (level <= 38) { m = 9; h = 1; }
        else if (level <= 44) { m = 8; h = 2; }
        else if (level <= 47) { m = 7; h = 3; }
        else if (level <= 50) { m = 6; h = 4; }
        else if (level <= 53) { m = 5; h = 5; }
        else if (level <= 56) { m = 4; h = 6; }
        else if (level <= 58) { m = 3; h = 7; }
        else if (level <= 61) { m = 2; h = 8; }
        else if (level <= 64) { m = 1; h = 9; }
        else { h = 10; }

        List<QuizData> selected = new List<QuizData>();
        selected.AddRange(PickByCategory(easy, e));
        selected.AddRange(PickByCategory(medium, m));
        selected.AddRange(PickByCategory(hard, h));

        return selected;
    }

    private List<QuizData> PickByCategory(List<QuizData> source, int count)
    {
        if (count == 0) return new List<QuizData>();

        var arithmetic = source.FindAll(q => q.category == "arithmetic_dyscalculia");
        var practical = source.FindAll(q => q.category == "practical_dyscalculia");
        var lexical = source.FindAll(q => q.category == "lexical_dyscalculia");

        Shuffle(arithmetic);
        Shuffle(practical);
        Shuffle(lexical);

        int each = count / 3;
        int remain = count % 3;

        List<QuizData> result = new List<QuizData>();
        result.AddRange(arithmetic.GetRange(0, Mathf.Min(each, arithmetic.Count)));
        result.AddRange(practical.GetRange(0, Mathf.Min(each, practical.Count)));
        result.AddRange(lexical.GetRange(0, Mathf.Min(each, lexical.Count)));

        List<QuizData> remainList = new List<QuizData>();
        if (arithmetic.Count > each) remainList.AddRange(arithmetic.GetRange(each, arithmetic.Count - each));
        if (practical.Count > each) remainList.AddRange(practical.GetRange(each, practical.Count - each));
        if (lexical.Count > each) remainList.AddRange(lexical.GetRange(each, lexical.Count - each));

        Shuffle(remainList);
        result.AddRange(remainList.GetRange(0, Mathf.Min(remain, remainList.Count)));

        return result;
    }

    private void Shuffle(List<QuizData> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }

}
