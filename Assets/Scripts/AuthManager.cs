using UnityEngine;
using TMPro;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using System.Threading.Tasks;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;

public class AuthManager : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField emailInput;
    public TMP_InputField passwordInput;
    public GameObject mainButtonPanel;
    public TextMeshProUGUI loginErrorText;
    public GameObject LoginPanel;
    public GameObject LoginbuttonPanel;
    private FirebaseAuth auth;
    private FirebaseFirestore db;
    private bool isEmailInputActive = false;
    public SignUpManager signUpManager;
    public GameObject PlayButton;
    public GameObject GapCheckButton;

    void Start()
    {
        auth = FirebaseAuth.DefaultInstance;
        db = FirebaseFirestore.DefaultInstance;
        
        LoginPanel.gameObject.SetActive(false);

        emailInput.gameObject.SetActive(false);
        passwordInput.gameObject.SetActive(false);
        loginErrorText.gameObject.SetActive(false);

        if (auth.CurrentUser != null)
        {
            string userId = auth.CurrentUser.UserId;
            string email = auth.CurrentUser.Email;

            DataManager.Instance.SetGuestMode(false);
            DataManager.Instance.SetUserId(userId);

            mainButtonPanel.SetActive(true);
            Debug.Log($"[AuthManager] 자동 로그인 성공 - UserId: {userId}, Email: {email}");
            LoginbuttonPanel.gameObject.SetActive(false);
            // Firestore에서 언어 로드 및 사용자 데이터 로드
            LoadUserLanguageFromFirestore(userId);
            _ = LoadUserDataAndStart();
        }
        else
        {
            mainButtonPanel.SetActive(false);
            Debug.Log("[AuthManager] 로그인 정보 없음 - 로그인 패널 활성화");
        }
    }

    public void OnEmailLoginButtonClicked()
    {
        SFXManager.Instance.PlayClick();
        if (!isEmailInputActive)
        {
            LoginPanel.gameObject.SetActive(true);
            emailInput.gameObject.SetActive(true);
            passwordInput.gameObject.SetActive(true);
            isEmailInputActive = true;
        }
        else
        {
            string email = emailInput.text.Trim();
            string password = passwordInput.text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Email and password cannot be empty.");
                return;
            }
            Checkuser(email, password);
            //SignInWithEmail(email, password);
        }
    }

    public void ShowLoginPanel()
    {
        LoginPanel.gameObject.SetActive(true);
        emailInput.gameObject.SetActive(true);
        passwordInput.gameObject.SetActive(true);
        isEmailInputActive = true;
    }

    public void HindLoginPanel()
    {
        LoginPanel.gameObject.SetActive(false);
        emailInput.gameObject.SetActive(false);
        passwordInput.gameObject.SetActive(false);
        isEmailInputActive = false;
    }

    public async void Checkuser(string email, string password)
    {
        try
        {
            var query = db.Collection("users").WhereEqualTo("email", email);
            var snapshot = await query.GetSnapshotAsync();
            Debug.Log(snapshot + "로그인 쿼리 결과");
            if (snapshot.Count > 0)
            {
                Debug.Log("기존 회원 존재: 로그인 유도");
                SignInWithEmail(email, password);
                return;
            }

            Debug.Log(email + "은 없는 회원");
            //signUpManager.SignUp(email, password);
        }
        catch (System.Exception ex)
        {
            Debug.LogError("[회원가입] Firestore 쿼리 실패: " + ex.Message);
            ShowError("Failed to check existing user.");
        }
    }

    public async void SignInWithEmail(string email, string password)
    {
        try
        {
            var result = await auth.SignInWithEmailAndPasswordAsync(email, password);
            if (result != null)
            {
                Debug.Log("[AuthManager] 로그인 성공! 패널 비활성화 시도");
                DataManager.Instance.SetGuestMode(false);
                LoginPanel.SetActive(false);

                // ▼ Deprecated API 교체
                MainMenuManager menu = FindFirstObjectByType<MainMenuManager>();
                if (menu != null)
                {
                    menu.isGapCheck();
                    Debug.Log("gapCheck 호출");
                }
                else
                {
                    Debug.LogWarning("MainMenuManager 인스턴스를 찾을 수 없습니다.");
                }

                if (LoginbuttonPanel != null)
                {
                    Debug.Log("[AuthManager] LoginbuttonPanel is not null");
                    LoginbuttonPanel.SetActive(false);
                    Debug.Log("[AuthManager] LoginbuttonPanel.SetActive(false) 실행 완료");
                }
                else
                {
                    Debug.LogError("[AuthManager] LoginbuttonPanel is NULL!");
                }

                mainButtonPanel.SetActive(true);
            }
        }
        catch (System.Exception ex)
        {
            ShowError("Login Failed.");
            Debug.LogError("[AuthManager] 이메일 로그인 실패: " + ex.Message);
        }
    }

    public void OnGuestLoginClicked()
    {
        string guestId = "guest_" + System.Guid.NewGuid().ToString();
        SFXManager.Instance.PlayClick();

        DataManager.Instance.SetGuestMode(true);
        DataManager.Instance.SetUserId(guestId);

        LoginPanel.SetActive(false);
        mainButtonPanel.SetActive(true);
        LoginbuttonPanel.SetActive(false);
        GapCheckButton.SetActive(false);
        PlayButton.SetActive(true);
        Debug.Log($"[AuthManager] 게스트 로그인 - UserId: {guestId}");
    }

    void ShowError(string message)
    {
        loginErrorText.text = message;
        loginErrorText.gameObject.SetActive(true);
    }

    async Task LoadUserDataAndStart()
    {
        Debug.Log("[AuthManager] Firestore 사용자 데이터 로드 시작");
        await DataManager.Instance.LoadUserData();

        if (DataManager.Instance.IsUserDataLoaded)
        {
            Debug.Log($"[AuthManager] 사용자 데이터 로드 완료 - 레벨: {DataManager.Instance.Level}");
        }
        else
        {
            Debug.LogWarning("[AuthManager] 사용자 데이터 로드 실패 또는 미완료");
        }
    }

    async void LoadUserLanguageFromFirestore(string userId)
    {
        try
        {
            DocumentReference docRef = db.Collection("users").Document(userId);
            DocumentSnapshot snapshot = await docRef.GetSnapshotAsync();

            if (snapshot.Exists && snapshot.ContainsField("language"))
            {
                string langCode = snapshot.GetValue<string>("language");

                string unityLangCode = langCode.Replace("_", "-");
                DataManager.Instance.SetLanguageCode(unityLangCode);

                Debug.Log($"[AuthManager] Firestore에서 언어 설정 불러오기 성공 - language: {langCode} → Unity: {unityLangCode}");

                var locales = LocalizationSettings.AvailableLocales.Locales;
                Locale targetLocale = locales.Find(locale => locale.Identifier.Code == unityLangCode);

                if (targetLocale != null)
                {
                    LocalizationSettings.SelectedLocale = targetLocale;
                    Debug.Log($"[AuthManager] UI 언어 설정 적용됨: {unityLangCode}");
                }
                else
                {
                    Debug.LogWarning($"[AuthManager] 해당 언어 코드에 대한 Locale 없음: {unityLangCode}");
                }
            }
            else
            {
                Debug.LogWarning("[AuthManager] 언어 설정 필드 없음 - 기본 언어 사용");
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError("[AuthManager] Firestore 언어 설정 불러오기 실패: " + ex.Message);
        }
    }
}
