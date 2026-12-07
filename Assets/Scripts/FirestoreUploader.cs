using Firebase.Firestore;
using UnityEngine;
using System.Collections.Generic;

public class FirestoreUploader : MonoBehaviour
{
    public static FirestoreUploader Instance;

    private FirebaseFirestore db;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            db = FirebaseFirestore.DefaultInstance;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ✅ 일반 게임 결과 업로드
    public async void UploadGameResult(GameResultData result)
    {
        try
        {
            DocumentReference docRef = db.Collection("game_results").Document();

            Dictionary<string, object> data = new Dictionary<string, object>
            {
                { "user_id", result.user_id },
                { "score", result.score },
                { "verbal_total", result.verbal_total },
                { "verbal_correct", result.verbal_correct },
                { "practical_total", result.practical_total },
                { "practical_correct", result.practical_correct },
                { "arithmetic_total", result.arithmetic_total },
                { "arithmetic_correct", result.arithmetic_correct },
                { "duration_ms", result.duration_ms },
                { "timestamp", Timestamp.GetCurrentTimestamp() }
            };

            await docRef.SetAsync(data);
            Debug.Log("[FirestoreUploader] 게임 결과 업로드 성공");
        }
        catch (System.Exception e)
        {
            Debug.LogError("[FirestoreUploader] 게임 결과 업로드 실패: " + e.Message);
        }
    }

    // ✅ Boss 게임 결과 업로드
    public async void UploadBossGameResult(BossGameResultData result)
    {
        try
        {
            DocumentReference docRef = db.Collection("boss_results").Document();

            // 10개의 퀴즈 결과 리스트를 Firestore에 Dictionary 배열로 저장
            List<Dictionary<string, object>> quizResults = new List<Dictionary<string, object>>();
            foreach (var quiz in result.results)
            {
                quizResults.Add(new Dictionary<string, object>
                {
                    { "quiz_id", quiz.quiz_id },
                    { "selected_index", quiz.selected_index },
                    { "correct", quiz.correct },
                    { "response_time", quiz.response_time }
                });
            }

            Dictionary<string, object> data = new Dictionary<string, object>
            {
                { "user_id", result.user_id },            // 수정됨
                { "language", result.language },
                { "timestamp", Timestamp.GetCurrentTimestamp() },
                { "quiz_results", quizResults }
            };

            await docRef.SetAsync(data);
            Debug.Log("[FirestoreUploader] 보스 게임 결과 업로드 성공");
        }
        catch (System.Exception e)
        {
            Debug.LogError("[FirestoreUploader] 보스 게임 결과 업로드 실패: " + e.Message);
        }
    }
}
