using UnityEngine;
using Firebase;
using Firebase.Extensions;

public class FirebaseManager : MonoBehaviour
{
    public static bool IsInitialized { get; private set; } = false;

    void Awake()
    {
        // 이미 초기화되었다면 건너뛰기
        if (IsInitialized) return;

        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                IsInitialized = true;
                Debug.Log("Firebase 초기화 성공");
            }
            else
            {
                Debug.LogError("Firebase 초기화 실패: " + task.Result);
            }
        });
    }
}