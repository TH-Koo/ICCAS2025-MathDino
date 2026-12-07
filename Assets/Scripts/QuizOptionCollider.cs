using UnityEngine;

public class QuizOptionCollider : MonoBehaviour
{
    [HideInInspector] public bool isCorrect = false;  // Inspector 노출 제거, 기본값 false

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            QuizSystem quizSystem = FindFirstObjectByType<QuizSystem>();
            if (quizSystem != null)
            {
                quizSystem.OnOptionCollision(isCorrect);
            }
        }
    }
}
