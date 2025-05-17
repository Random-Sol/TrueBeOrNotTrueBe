using UnityEngine;
using UnityEngine.UI;

public class LoginUIManager : MonoBehaviour
{
    public InputField IdField;
    public InputField PasswordField;
    public Text MessageText;
    public GameObject LoginResultWindow;
    public Button LoginButton;
    public Button CreateButton;
    public Button ContinueButton;
    public LoginManager LoginManager;
    private bool IsLoginSuccess = false;


    void Start()
    {
        LoginResultWindow.SetActive(false);
    }

    public void OnLoginButtonClicked()
    {
        string id = IdField.text;
        string pw = PasswordField.text;
        if (LoginManager.Login(id, pw))
        {
            MessageText.text = "로그인 성공!";
            LoginResultWindow.SetActive(true);
            IsLoginSuccess = true;
        }
        else
        {
            MessageText.text = "아이디 또는 비밀번호가 틀립니다.";
            LoginResultWindow.SetActive(true);
            IsLoginSuccess = false;
        }
    }

    public void OnRegisterButtonClicked()
    {
        string id = IdField.text;
        string pw = PasswordField.text;
        if (LoginManager.Register(id, pw))
        {
            MessageText.text = "회원가입 성공!";
            LoginResultWindow.SetActive(true);
            IsLoginSuccess = false;
        }
        else
        { 
            MessageText.text = "이미 존재하는 아이디입니다.";
            LoginResultWindow.SetActive(true);
            IsLoginSuccess = false;
        }
    }

    public void OnContinueClicked()
    {
        Debug.Log(IsLoginSuccess);
        if (IsLoginSuccess)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("LobbyScene"); // 빌드 세팅에 등록된 씬 이름
        }
        else
        {
            LoginResultWindow.SetActive(false);
        }
    }
}