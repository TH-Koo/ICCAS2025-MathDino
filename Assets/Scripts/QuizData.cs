using System;

[Serializable]
public class QuizData
{
    public string quiz_id;

    // 언어별 질문 (Firestore 데이터 구조)
    public string question_ko_KR;
    public string question_en_US;
    public string question_en_UK;
    public string question_de_DE;

    public string option1;
    public string option2;
    public string answer;
    public string correctAnswer;
    public int correctIndex;
    public string level;
    public string category;

    // FirestoreQuizLoader에서 직접 할당하는 필드
    public string localizedQuestion;

    /// <summary>
    /// 언어 코드에 맞는 질문 텍스트 반환
    /// (localizedQuestion이 우선, 없으면 언어별 필드 확인)
    /// </summary>
    public string GetLocalizedQuestion(string langCode)
    {
        if (!string.IsNullOrEmpty(localizedQuestion))
            return localizedQuestion;

        switch (langCode)
        {
            case "ko-KR":
            case "ko_KR":
                return string.IsNullOrEmpty(question_ko_KR) ? question_en_US : question_ko_KR;

            case "en-UK":
            case "en_UK":
                return string.IsNullOrEmpty(question_en_UK) ? question_en_US : question_en_UK;

            case "de-DE":
            case "de_DE":
                return string.IsNullOrEmpty(question_de_DE) ? question_en_US : question_de_DE;

            case "en-US":
            case "en_US":
            default:
                return string.IsNullOrEmpty(question_en_US) ? "No Question Available" : question_en_US;
        }
    }
}
