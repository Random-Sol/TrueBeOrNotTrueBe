using System.IO;
using UnityEngine;

public class LoginManager : MonoBehaviour
{
    private string UserInfoFilePath;
    private UserList UserList;
    private string CurrentUserID = ""; //현재 로그인한 유저의 ID

    private void Awake()
    {
        if (Shared.LoginManager == null)
            Shared.LoginManager = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        UserInfoFilePath = Path.Combine(Application.persistentDataPath, "PlayerInfo.json");
        LoadUserList();
    }

    void LoadUserList()      // 유저 리스트 불러오기
    {
        if (File.Exists(UserInfoFilePath))
        {
            string json = File.ReadAllText(UserInfoFilePath);
            UserList = JsonUtility.FromJson<UserList>(json);
        }
        else
        {
            UserList = new UserList();
            SaveUserList();
        }
    }

    void SaveUserList() // 유저 리스트 저장
    {
        string json = JsonUtility.ToJson(UserList, true);
        File.WriteAllText(UserInfoFilePath, json);
    }

    public bool Login(string id, string password)    // 로그인
    {
        if (UserList.Users.Exists(u => u.Id == id && u.Password == password))
        {
            CurrentUserID = id; // [추가 2] 로그인 성공 시 ID 저장!
            return true;
        }
        return false;
    }

    public string GetLoggedInID()
    {
        return CurrentUserID;
    }

    public bool Register(string id, string password)     // 회원가입
    {
        if (UserList.Users.Exists(u => u.Id == id))
            return false; // 이미 존재

        UserList.Users.Add(new User { Id = id, Password = password });
        SaveUserList();
        return true;
    }
}