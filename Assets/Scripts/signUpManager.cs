using UnityEngine;
using TMPro;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using UnityEngine.UI;
using System.Globalization;
using System.Threading.Tasks;

public class SignUpManager : MonoBehaviour
{
    [Header("UI")]
    public TMP_InputField SignUp_Email_Input;
    public TMP_InputField SignUp_Password_Input;
    public GameObject mainButtonPanel;
    public GameObject LoginButtonPanel;
    public TextMeshProUGUI signUpErrorText;
    public GameObject SignUpPanel;
    private FirebaseAuth auth;
    private FirebaseFirestore db;


    void Start()
    {
        auth = FirebaseAuth.DefaultInstance;
        db = FirebaseFirestore.DefaultInstance;

        SignUp_Email_Input.gameObject.SetActive(false);
        SignUp_Password_Input.gameObject.SetActive(false);
        signUpErrorText.gameObject.SetActive(false);

        mainButtonPanel.SetActive(false);

    }

    public void OnSignUpButtonClicked()
    {
        Debug.Log("회원가입 버튼 로그");
        SFXManager.Instance.PlayClick();


            string email = SignUp_Email_Input.text.Trim();
            string password = SignUp_Password_Input.text;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ShowError("Email and password cannot be empty.");
                return;
            }

            SignUp(email, password);
        
    }

    public void showSignUpPanel()
    {
        SignUpPanel.SetActive(true);
        SignUp_Email_Input.gameObject.SetActive(true);
        SignUp_Password_Input.gameObject.SetActive(true);

    }

    public void hideSignUpPanel()
    {
        SignUpPanel.SetActive(false);
    }


    public async void SignUp(string email, string password)
    {
        Debug.Log("회원가입 확인"+email+"비번: "+password);



        try
        {
            var result = await auth.CreateUserWithEmailAndPasswordAsync(email, password);
            if (result != null)
            {
                string userId = result.User.UserId;
                string username = email.Split('@')[0];

                // 현재 시스템 언어 코드 가져오기
                string languageCode = CultureInfo.CurrentCulture.Name;  // 예: ko-KR, en-US

                // Firestore에 사용자 문서 생성
                DocumentReference docRef = db.Collection("users").Document(userId);
                await docRef.SetAsync(new
                {
                    created_at= Timestamp.GetCurrentTimestamp(),
                    email= email,
                    games_played=0,
                    is_guest = false,
                    language=languageCode,
                    last_login=Timestamp.GetCurrentTimestamp(),
                    level = 30,
                    total_score = 0,
                    username = username,

                });

                // DataManager에 정보 저장
                DataManager.Instance.SetGuestMode(false);
                DataManager.Instance.SetUserId(userId);
                DataManager.Instance.SetLanguageCode(languageCode);

                SignUpPanel.gameObject.SetActive(false);
                LoginButtonPanel.gameObject.SetActive(false);
                mainButtonPanel.SetActive(true);
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError("SignUp Failed: " + ex.Message);
            ShowError("Sign up failed!");
        }
    }

    private void ShowError(string message)
    {
        signUpErrorText.text = message;
        signUpErrorText.gameObject.SetActive(true);
    }
}
