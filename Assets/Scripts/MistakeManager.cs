using UnityEngine;
using System.Collections.Generic;
using System.IO;
using Firebase.Firestore;
using Firebase.Auth;
using System;

[System.Serializable]
public class QuizResultLog
{
    public string quiz_id;
    public string selectedAnswer;   // 사용자가 선택한 답
}

[System.Serializable]
public class QuizResultWrapper
{
    public List<QuizResultLog> results;
}

public class MistakeManager : MonoBehaviour
{

    /// <summary>
    /// Firebase Firestore에 오답 기록을 저장합니다. (로그인 유저 전용)
    /// </summary>
    public async void SaveToFirestore(List<QuizResultLog> logs)
    {
        var db = FirebaseFirestore.DefaultInstance;
        var user = FirebaseAuth.DefaultInstance.CurrentUser;

        if (user == null || string.IsNullOrEmpty(user.UserId))
        {
            Debug.LogWarning("유저 인증 정보 없음 - Firestore 저장 생략");
            return;
        }

        string userId = user.UserId;
        string userName = DataManager.Instance.Username;

        var userDoc = db.Collection("mistakes").Document(userId); // 문서 ID를 UID로 설정

        foreach (var log in logs)
        {
            Dictionary<string, object> logEntry = new Dictionary<string, object>
        {
            { "quiz_id", log.quiz_id },
            { "selected_answer", log.selectedAnswer }
        };

            Dictionary<string, object> updateData = new Dictionary<string, object>
        {
            { "user_id", userId },
            { "username", userName },
            { "timestamp", Timestamp.GetCurrentTimestamp() },
            { "logs", FieldValue.ArrayUnion(logEntry) } // 중복 없이 추가
        };

            try
            {
                await userDoc.SetAsync(updateData, SetOptions.MergeAll);
                Debug.Log($"Firestore에 UID '{userId}' 문서에 오답 추가 완료");
            }
            catch (Exception e)
            {
                Debug.LogError($"Firestore 저장 실패: {e.Message}");
            }
        }
    }



    // 아래는 고스트 유저 꺼
    private string path => Application.persistentDataPath + "/quiz_results.json";

    /// <summary>
    /// 오답 로그를 저장하고, 최신 40개까지만 유지합니다.
    /// </summary>
    public void Save(List<QuizResultLog> newData)
    {
        // 기존 데이터 로드
        List<QuizResultLog> existingData = Load();

        // 기존 + 새 데이터를 합치기
        existingData.AddRange(newData);

        // 최대 40개까지만 유지 (뒤에서부터 최신순)
        int maxCount = 40;
        if (existingData.Count > maxCount)
        {
            existingData = existingData.GetRange(existingData.Count - maxCount, maxCount);
        }

        // JSON으로 저장
        var wrapper = new QuizResultWrapper { results = existingData };
        string json = JsonUtility.ToJson(wrapper, true);
        File.WriteAllText(path, json);

        Debug.Log($"오답 총 {existingData.Count}개 저장 완료: {path}");
        PrintSavedWrongAnswers();
    }

    /// <summary>
    /// 저장된 오답 기록을 불러옵니다.
    /// </summary>
    public List<QuizResultLog> Load()
    {
        if (!File.Exists(path))
        {
            Debug.Log("저장된 오답 없음");
            return new List<QuizResultLog>();
        }

        string json = File.ReadAllText(path);
        var wrapper = JsonUtility.FromJson<QuizResultWrapper>(json);
        Debug.Log($"오답 {wrapper.results.Count}개 불러옴");
        return wrapper.results;
    }

    /// <summary>
    /// 저장된 오답 기록을 콘솔에 출력합니다.
    /// </summary>
    public void PrintSavedWrongAnswers()
    {
        List<QuizResultLog> logs = Load();

        if (logs.Count == 0)
        {
            Debug.Log("저장된 오답이 없습니다.");
            return;
        }

        Debug.Log($"저장된 오답 {logs.Count}개 출력:");

        foreach (var log in logs)
        {
            Debug.Log($"퀴즈 ID: {log.quiz_id}, 선택 답변: {log.selectedAnswer}");
        }
    }
}