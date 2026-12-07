using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MistakeNoteItem : MonoBehaviour
{
    [Header("Gemini 연동")]
    [SerializeField] private GeminiRequester geminiRequester;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI quizText;
    [SerializeField] private TextMeshProUGUI answerText;        // 새로 추가
    [SerializeField] private TextMeshProUGUI yourAnswerText;    // 새로 추가
    [SerializeField] private TextMeshProUGUI analysisText;
    [SerializeField] private Button prevButton;
    [SerializeField] private Button nextButton;

    public void Setup(string question, string selectedAnswer, string correctAnswer)
    {
        Debug.Log("[MistakeNoteItem] geminiRequester is null? " + (geminiRequester == null));

        if (geminiRequester == null)
        {
            geminiRequester = FindFirstObjectByType<GeminiRequester>();
            if (geminiRequester == null)
            {
                Debug.LogError("GeminiRequester를 찾을 수 없습니다.");
                return;
            }
        }

        Debug.Log($"[MistakeNoteItem] Setup 호출: {question}, {selectedAnswer}, {correctAnswer}");

        // 문제와 답 표시
        quizText.text = question;
        answerText.text = $"{correctAnswer}";
        yourAnswerText.text = $"{selectedAnswer}";
        analysisText.text = $"Loading AI feedback...";
        Debug.Log("확인용 3");
        string currentLang = DataManager.Instance.GetLanguageCode();
        string language = currentLang switch
        {
            "ko-KR" => "Korean",
            "de-DE" => "German",
            "en-UK" => "British English",
            _ => "English"
        };
        Debug.Log("확인용 1");
        string prompt =
            $"You are the teacher Jane character in the treatment game for dyscalculia. " +
            $"You should give advice and analysis how to solve question to users who are 6-12 years old. " +
            $"Quiz is '{question}', " +
            $"user chose '{selectedAnswer}' but correct answer is '{correctAnswer}'. " +
            $"Please kindly and easily advise user on how to study and solve the quiz within 1 ~ 2 sentences in {language}. " +
            $"Please skip greetings.";
        Debug.Log("확인용 2");
        StartCoroutine(geminiRequester.RequestGeminiFeedback(prompt, response =>
        {
            Debug.Log("LLM 확인" + response);
            analysisText.text = response;
        }));
    }
   
}
