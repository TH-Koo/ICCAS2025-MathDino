using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using TMPro;
using Firebase.Auth;
using Firebase.Firestore;
using System.Collections.Generic;

public class OptionsController : MonoBehaviour
{
    [Header("Audio Sliders")]
    public Slider bgmSlider;
    public Slider sfxSlider;

    [Header("Panels")]
    public GameObject optionsPanel;
    public GameObject mainButtonPanel;

    [Header("Language Flags (선택 버튼들)")]
    public GameObject buttonUS;
    public GameObject buttonUK;
    public GameObject buttonKR;
    public GameObject buttonDE;

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("User Info")]
    public TextMeshProUGUI userInfoText;
    public Button logoutButton;

    // ====== 언어 이미지: 3개(영어/한국어/독일어)만 사용 ======
    [Header("Language UI (간소화)")]
    public Image languageImage;       // 표시할 이미지
    public Sprite spriteEnglish;      // 영어 (en-US, en-UK 모두 공용)
    public Sprite spriteKorean;       // 한국어 (ko-KR)
    public Sprite spriteGerman;       // 독일어 (de-DE)

    void Start()
    {
        UpdateUserInfo();
        if (SFXManager.Instance != null) SFXManager.Instance.PlayClick();
        if (logoutButton != null) logoutButton.onClick.AddListener(OnLogoutButtonClicked);

        if (bgmSlider != null)
            bgmSlider.value = PlayerPrefs.GetFloat("BGMVolume", 1.0f);

        if (sfxSlider != null && sfxSource != null)
            sfxSlider.value = sfxSource.volume;

        // 시작 시 현재 언어 이미지 반영
        UpdateLanguageImage();
    }

    // 옵션 열기 (외부에서 호출)
    public void OpenOptions()
    {
        if (optionsPanel != null) optionsPanel.SetActive(true);
        if (SFXManager.Instance != null) SFXManager.Instance.PlayClick();
        if (mainButtonPanel != null) mainButtonPanel.SetActive(false);
        UpdateUserInfo();
        UpdateLanguageImage();
    }

    public void OnBackButton()
    {
        if (SFXManager.Instance != null) SFXManager.Instance.PlayClick();
        if (optionsPanel != null) optionsPanel.SetActive(false);
        if (mainButtonPanel != null) mainButtonPanel.SetActive(true);
    }

    public void OnBgmVolumeChanged(float value)
    {
        if (BGMManager.Instance != null)
            BGMManager.Instance.SetVolume(value);
    }

    public void OnSfxVolumeChanged(float value)
    {
        if (SFXManager.Instance != null)
            SFXManager.Instance.SetVolume(value);
    }

    public void OnLanguageSelected(string langCode)
    {
        // PlayerPrefs + DataManager
        PlayerPrefs.SetString("language", langCode);
        Debug.Log("Language set to: " + langCode);
        DataManager.Instance.SetLanguageCode(langCode);

        // Unity Localization 적용
        Locale selectedLocale = null;
        foreach (var locale in LocalizationSettings.AvailableLocales.Locales)
        {
            if (locale.Identifier.Code == langCode)
            {
                selectedLocale = locale;
                break;
            }
        }
        if (selectedLocale != null)
        {
            LocalizationSettings.SelectedLocale = selectedLocale;
            Debug.Log("Changed locale to: " + selectedLocale.Identifier);
        }
        else
        {
            Debug.LogWarning("Locale not found for code: " + langCode);
        }

        // Firestore에 언어 정보 업데이트 (게스트 제외)
        if (!DataManager.Instance.GetIsGuest())
        {
            string userId = DataManager.Instance.GetUserId();
            FirebaseFirestore db = FirebaseFirestore.DefaultInstance;

            Dictionary<string, object> update = new Dictionary<string, object>
            {
                { "language", langCode }
            };

            db.Collection("users").Document(userId).UpdateAsync(update).ContinueWith(task =>
            {
                if (task.IsCompleted && !task.IsFaulted)
                    Debug.Log("✅ Firestore에 언어 설정 업데이트 완료: " + langCode);
                else
                    Debug.LogWarning("⚠️ Firestore 언어 업데이트 실패: " + task.Exception);
            });
        }
        else
        {
            Debug.Log("👤 게스트 계정이므로 Firestore 업데이트 생략");
        }

        // 이미지 즉시 갱신
        UpdateLanguageImage();
    }

    public void OnAnalysisButton()
    {
        SceneManager.LoadScene("AnalysisScene");
    }

    // 보스게임 시작 버튼 (이전 요청 반영)
    public void OnBossGameButton()
    {
        Debug.Log("[OptionsController] 보스게임 시작 버튼 클릭됨");
        SceneManager.LoadScene("BossGame");
    }

    public void UpdateUserInfo()
    {
        if (DataManager.Instance.GetIsGuest())
        {
            if (userInfoText != null) userInfoText.text = "Hello, guest";
        }
        else
        {
            string id = DataManager.Instance.GetUserId();
            string email = FirebaseAuth.DefaultInstance?.CurrentUser?.Email;
            if (userInfoText != null) userInfoText.text = (!string.IsNullOrEmpty(email) ? email : id);
        }
    }

    public void OnLogoutButtonClicked()
    {
        Debug.Log("🔒 로그아웃 버튼 클릭됨");
        FirebaseAuth.DefaultInstance.SignOut();
        DataManager.Instance.SetGuestMode(true);
        DataManager.Instance.SetUserId("guest_" + System.Guid.NewGuid());
        SceneManager.LoadScene("MainMenu");
    }

    // ====== 언어 이미지 갱신 (영어/한국어/독일어만 구분) ======
    private void UpdateLanguageImage()
    {
        if (languageImage == null) return;

        string code = GetSafeLanguageCode().Replace('_', '-'); // 포맷 정규화

        // 영어(미/영), 한국어, 독일어로만 매핑
        if (code == "en-US" || code == "en-UK")
        {
            if (spriteEnglish != null) languageImage.sprite = spriteEnglish;
        }
        else if (code == "de-DE")
        {
            if (spriteGerman != null) languageImage.sprite = spriteGerman;
        }
        else // 기본: 한국어
        {
            if (spriteKorean != null) languageImage.sprite = spriteKorean;
        }

        languageImage.SetAllDirty();
    }

    private string GetSafeLanguageCode()
    {
        string code = DataManager.Instance != null ? DataManager.Instance.GetLanguageCode() : "";
        if (string.IsNullOrEmpty(code))
        {
            Debug.LogWarning("[OptionsController] 언어 코드가 비어있어 기본값 'en-US' 사용");
            code = "en-US";
        }
        return code;
    }
}
