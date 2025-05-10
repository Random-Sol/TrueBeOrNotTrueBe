using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LobbyUIManager : MonoBehaviour
{
    [Header("Lobby Buttons")]
    public Button SinglePlayButton;
    public Button MultiPlayButton;
    public Button SettingButton;
    public Button ExitButton;

    [Header("패널/박스")]
    public GameObject SettingPanel;
    public GameObject MessagePanel;

    void Start()
    {
        if (SettingPanel != null)
            SettingPanel.SetActive(false);
    }

    public void OnSinglePlayClicked()
    {
        //UnityEngine.SceneManagement.SceneManager.LoadScene(""); 
    }

    public void OnMultiPlayClicked()
    {
        //UnityEngine.SceneManagement.SceneManager.LoadScene("");
    }

    public void OnSettingClicked()
    {
        // 설정창 열기
        if (SettingPanel != null)
            SettingPanel.SetActive(true);
    }
     
    public void OnExitClicked()
    {
        // 게임 종료 (에디터에서는 멈추기)
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
