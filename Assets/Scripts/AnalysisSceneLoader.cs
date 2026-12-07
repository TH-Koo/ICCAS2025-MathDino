using UnityEngine;
using UnityEngine.SceneManagement;
using Firebase.Firestore;
using System.Collections.Generic;
using System.Threading.Tasks;

public class AnalysisSceneLoader : MonoBehaviour
{
    private FirebaseFirestore db;
    private string userId;

    public GameObject loadingPanel; // 로딩 중 표시할 UI

    void Start()
    {
        db = FirebaseFirestore.DefaultInstance;
        userId = DataManager.Instance.GetUserId();
    }

    public void OnClickLoadAnalysisScene()
    {
        loadingPanel.SetActive(true); // 로딩 패널 표시
        LoadDataAndMoveScene();
    }

    private async void LoadDataAndMoveScene()
    {
        try
        {
            Query query = db.Collection("game_results")
                .WhereEqualTo("user_id", userId)
                .OrderByDescending("timestamp")
                .Limit(11);

            QuerySnapshot snapshot = await query.GetSnapshotAsync();

            List<GameResultData> tempList = new List<GameResultData>();

            foreach (DocumentSnapshot doc in snapshot.Documents)
            {
                if (doc.Exists)
                {
                    GameResultData data = doc.ConvertTo<GameResultData>();
                    tempList.Add(data);
                }
            }

            Debug.Log($"[AnalysisSceneLoader] 불러온 결과 개수: {tempList.Count}");
            tempList.Reverse(); // 최신 → 과거 순 → 과거 → 최신 순으로 전환

            DataManager.Instance.SetAnalysisResults(tempList);
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[AnalysisSceneLoader] 데이터 로딩 오류: {ex.Message}");
        }
        finally
        {
            loadingPanel.SetActive(false);
            SceneManager.LoadScene("AnalysisScene");
        }
    }
}
