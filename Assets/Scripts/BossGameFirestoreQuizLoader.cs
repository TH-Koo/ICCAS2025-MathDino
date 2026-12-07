using System.Collections.Generic;
using UnityEngine;
using Firebase.Firestore;
using System.Threading.Tasks;

public class BossGameFirestoreQuizLoader : MonoBehaviour
{
    public List<QuizData> loadedQuizzes { get; private set; } = new List<QuizData>();
    public bool IsQuizLoadCompleted { get; private set; } = false;

    private void Awake()
    {
        LoadQuizzesAsync();
    }

    public async void LoadQuizzesAsync()
    {
        FirebaseFirestore db = FirebaseFirestore.DefaultInstance;
        string langCode = DataManager.Instance.GetLanguageCode(); // 예: "ko-KR", "en-UK"

        try
        {
            // Firestore에서 전체 퀴즈 가져오기
            QuerySnapshot snapshot = await db.Collection("quizzes").GetSnapshotAsync();

            loadedQuizzes.Clear();

            foreach (DocumentSnapshot doc in snapshot.Documents)
            {
                if (!doc.Exists) continue;

                Dictionary<string, object> data = doc.ToDictionary();

                // 언어 필터 적용: 해당 언어의 question_XXX 필드가 비어있지 않은 경우만
                bool hasQuestion = false;
                switch (langCode)
                {
                    case "ko-KR":
                        hasQuestion = data.ContainsKey("question_ko_KR") && !string.IsNullOrEmpty(data["question_ko_KR"]?.ToString());
                        break;
                    case "en-UK":
                        hasQuestion = data.ContainsKey("question_en_UK") && !string.IsNullOrEmpty(data["question_en_UK"]?.ToString());
                        break;
                    case "en-US":
                        hasQuestion = data.ContainsKey("question_en_US") && !string.IsNullOrEmpty(data["question_en_US"]?.ToString());
                        break;
                    case "de-DE":
                        hasQuestion = data.ContainsKey("question_de_DE") && !string.IsNullOrEmpty(data["question_de_DE"]?.ToString());
                        break;
                }

                if (!hasQuestion) continue;

                // QuizData 생성
                QuizData quiz = new QuizData
                {
                    quiz_id = data.ContainsKey("quiz_id") ? data["quiz_id"].ToString() : "",
                    question_ko_KR = data.ContainsKey("question_ko_KR") ? data["question_ko_KR"].ToString() : "",
                    question_en_US = data.ContainsKey("question_en_US") ? data["question_en_US"].ToString() : "",
                    question_en_UK = data.ContainsKey("question_en_UK") ? data["question_en_UK"].ToString() : "",
                    question_de_DE = data.ContainsKey("question_de_DE") ? data["question_de_DE"].ToString() : "",
                    option1 = data.ContainsKey("option1") ? data["option1"].ToString() : "",
                    option2 = data.ContainsKey("option2") ? data["option2"].ToString() : "",
                    answer = data.ContainsKey("answer") ? data["answer"].ToString() : "",
                    category = data.ContainsKey("category") ? data["category"].ToString() : "",
                    level = data.ContainsKey("level") ? data["level"].ToString() : "",
                    correctIndex = data.ContainsKey("correctIndex") ? int.Parse(data["correctIndex"].ToString()) : 1
                };

                loadedQuizzes.Add(quiz);
            }

            // 무작위 섞기
            for (int i = 0; i < loadedQuizzes.Count; i++)
            {
                int rand = Random.Range(i, loadedQuizzes.Count);
                var temp = loadedQuizzes[i];
                loadedQuizzes[i] = loadedQuizzes[rand];
                loadedQuizzes[rand] = temp;
            }

            IsQuizLoadCompleted = true;
            Debug.Log($"[BossGameQuizLoader] {langCode} 언어 퀴즈 {loadedQuizzes.Count}개 로딩 완료");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[BossGameQuizLoader] 퀴즈 로딩 중 오류 발생: {e.Message}");
            IsQuizLoadCompleted = true; // 실패해도 완료 처리
        }
    }

    public QuizData GetNextQuiz()
    {
        if (loadedQuizzes.Count == 0)
        {
            Debug.LogWarning("[BossGameQuizLoader] 더 이상 퀴즈가 없습니다.");
            return null;
        }

        int index = Random.Range(0, loadedQuizzes.Count);
        QuizData selected = loadedQuizzes[index];
        loadedQuizzes.RemoveAt(index);
        return selected;
    }
}
