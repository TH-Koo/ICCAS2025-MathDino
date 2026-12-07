using System;
using Firebase.Firestore;

[FirestoreData] // 🔹 Firestore 직렬화 대상 클래스임을 명시
[Serializable]
public class GameResultData
{
    [FirestoreProperty]
    public string user_id { get; set; }

    [FirestoreProperty]
    public int score { get; set; }

    [FirestoreProperty]
    public int verbal_total { get; set; }

    [FirestoreProperty]
    public int verbal_correct { get; set; }

    [FirestoreProperty]
    public int practical_total { get; set; }

    [FirestoreProperty]
    public int practical_correct { get; set; }

    [FirestoreProperty]
    public int arithmetic_total { get; set; }

    [FirestoreProperty]
    public int arithmetic_correct { get; set; }

    [FirestoreProperty]
    public long duration_ms { get; set; } // 게임 소요시간 (밀리초 단위)

    [FirestoreProperty]
    public DateTime timestamp { get; set; } // ISO 8601 형식 날짜
}
