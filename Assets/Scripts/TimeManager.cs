using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using System.Collections;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

    [Header("UI Elements")]
    public Slider timeSlider;
    public TextMeshProUGUI timeText;
    public LocalizedString estimateTimeLocalized;

    [Header("Time Settings")]
    public float maxTime = 60f;
    private float currentTime;
    private bool isRunning = true;

    private bool localizationReady = false;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        currentTime = maxTime;
        StartCoroutine(InitializeLocalizationAndStart());
    }

    IEnumerator InitializeLocalizationAndStart()
    {
        yield return LocalizationSettings.InitializationOperation;
        localizationReady = true;
        UpdateUI();
    }

    void Update()
    {
        if (!isRunning || !localizationReady) return;

        currentTime -= Time.deltaTime;

        if (currentTime <= 0)
        {
            currentTime = 0;
            isRunning = false;

            // 🎯 캐릭터 즉시 멈추고 슬픔 애니메이션 재생
            PlayerController player = FindFirstObjectByType<PlayerController>();
            if (player != null)
            {
                player.PlaySadAnimation();
            }

            GameOver();
        }

        UpdateUI();
    }

    void UpdateUI()
    {
        if (!localizationReady) return;

        timeSlider.value = currentTime / maxTime;
        int displayTime = Mathf.CeilToInt(currentTime);

        estimateTimeLocalized.Arguments = new object[] { displayTime };

        var operation = estimateTimeLocalized.GetLocalizedStringAsync();
        operation.Completed += handle =>
        {
            timeText.text = handle.Result;
        };
    }

    public void AddTime(float amount)
    {
        currentTime += amount;
        if (currentTime > maxTime) currentTime = maxTime;
        UpdateUI();
    }

    public void SubtractTime(float amount)
    {
        currentTime -= amount;
        if (currentTime < 0) currentTime = 0;
        UpdateUI();
    }

    public void PauseTime()
    {
        isRunning = false;
    }

    public void ResumeTime()
    {
        isRunning = true;
    }

    void GameOver()
    {
        Debug.Log("게임 오버!");
        GameManager.Instance?.ShowGameOver();
    }
        public float GetRemainingTime()
    {
        return currentTime;  // TimeManager 내부 변수
    }
}
