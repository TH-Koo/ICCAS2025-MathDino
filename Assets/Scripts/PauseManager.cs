using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class PauseManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject pausePanel;

    [Header("Dino (Animator 제어)")]
    public Animator dinoAnimator;            // 공룡 Animator (비워두면 자동 탐색)
    public string dinoObjectName = "Dino";
    public bool autoFindDino = true;

    [Header("Popups to Hide on Pause")]
    public GameObject correctPopup;          // 정답 팝업
    public GameObject wrongPopup;            // 오답 팝업

    [Header("Resume 설정")]
    [Tooltip("재개 시 재생할 기본 상태(없으면 비워두세요).")]
    public string resumeStateName = "";      // 예: "Idle" 클립이 있으면 지정

    private bool isPaused = false;

    // 🔹 공룡 렌더러들 캐시(비활성화 대신 렌더만 숨김)
    private List<Renderer> dinoRenderers = new List<Renderer>();

    private void Start()
    {
        if (autoFindDino && dinoAnimator == null)
        {
            var byName = GameObject.Find(dinoObjectName);
            if (byName != null) dinoAnimator = byName.GetComponentInChildren<Animator>();
            if (dinoAnimator == null)
            {
                var byTag = GameObject.FindWithTag("Dino");
                if (byTag != null) dinoAnimator = byTag.GetComponentInChildren<Animator>();
            }
        }

        if (dinoAnimator != null)
        {
            dinoAnimator.GetComponentsInChildren(true, dinoRenderers);
        }

        if (pausePanel != null) pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        pausePanel?.SetActive(true);
        SFXManager.Instance?.PlayClick();

        Time.timeScale = 0f;
        isPaused = true;

        // ✅ 애니메이터 정지
        if (dinoAnimator != null) dinoAnimator.speed = 0f;

        // ✅ 공룡 '보이기만' 숨김(렌더러 off)
        SetDinoVisible(false);

        // ✅ 팝업 끄기
        if (correctPopup != null && correctPopup.activeSelf) correctPopup.SetActive(false);
        if (wrongPopup != null && wrongPopup.activeSelf)     wrongPopup.SetActive(false);
    }

    public void ResumeGame()
    {
        pausePanel?.SetActive(false);
        SFXManager.Instance?.PlayClick();

        Time.timeScale = 1f;
        isPaused = false;

        if (dinoAnimator != null)
        {
            // 혹시 남아있을 트리거 초기화
            dinoAnimator.ResetTrigger("Correct");
            dinoAnimator.ResetTrigger("Wrong");

            // ✅ 포즈 초기화 후 재생
            dinoAnimator.Rebind();
            dinoAnimator.Update(0f);

            if (!string.IsNullOrEmpty(resumeStateName))
            {
                dinoAnimator.Play(resumeStateName, 0, 0f);
                dinoAnimator.Update(0f);
            }

            dinoAnimator.speed = 1f;
        }

        // ✅ 공룡 다시 보이게
        SetDinoVisible(true);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SFXManager.Instance?.PlayClick();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    private void SetDinoVisible(bool visible)
    {
        if (dinoRenderers == null || dinoRenderers.Count == 0)
        {
            if (dinoAnimator != null)
                dinoAnimator.GetComponentsInChildren(true, dinoRenderers);
        }
        foreach (var r in dinoRenderers)
        {
            if (r != null) r.enabled = visible;
        }
    }
}
