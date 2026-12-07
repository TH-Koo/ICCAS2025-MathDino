using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class GeminiRequester : MonoBehaviour
{
    [SerializeField] private string feedbackEndpoint = string.Empty;

    public IEnumerator RequestGeminiFeedback(string prompt, Action<string> onResult)
    {
        if (!Uri.TryCreate(feedbackEndpoint, UriKind.Absolute, out var endpoint) ||
            endpoint.Scheme != Uri.UriSchemeHttps)
        {
            onResult?.Invoke(string.Empty);
            yield break;
        }

        var payload = new FeedbackRequest { prompt = prompt };
        byte[] body = Encoding.UTF8.GetBytes(JsonUtility.ToJson(payload));
        using var request = new UnityWebRequest(endpoint, UnityWebRequest.kHttpVerbPOST);
        request.uploadHandler = new UploadHandlerRaw(body);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.timeout = 20;

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning("The feedback service did not return a successful response.");
            onResult?.Invoke(string.Empty);
            yield break;
        }

        FeedbackResponse feedback;
        try
        {
            feedback = JsonUtility.FromJson<FeedbackResponse>(request.downloadHandler.text);
        }
        catch (ArgumentException)
        {
            Debug.LogWarning("The feedback service returned invalid JSON.");
            onResult?.Invoke(string.Empty);
            yield break;
        }

        onResult?.Invoke(feedback?.text ?? string.Empty);
    }

    [Serializable]
    private class FeedbackRequest
    {
        public string prompt;
    }

    [Serializable]
    private class FeedbackResponse
    {
        public string text = string.Empty;
    }
}
