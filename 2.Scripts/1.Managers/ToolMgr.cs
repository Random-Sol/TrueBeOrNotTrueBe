using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SimpleJSON;
using UnityEngine.Networking;

public class ToolMgr : MonoBehaviour
{
    public Text TEXTINPUT;
    public Text TEXTUSER;

    string Http = "http://58.78.211.182:3000/";

    string ConnectUrl = "process/dbconnect";
    string DisConnectUrl = "process/dbdisconnect";
    string UserSelectUrl = "process/userselect";

    IEnumerator DBPost(string Url, string Num)
    {
        WWWForm form = new WWWForm();
        form.AddField("num", Num);

        UnityWebRequest www = UnityWebRequest.Post(Url, form); // Get(전달값없음),Post(전달값있음,생성), Put(수정을 담당,업데이트)

        yield return www.SendWebRequest(); // 코루틴이여야함 비동기방식으로 하기때문 서버가 던져줄때 실행

        Debug.Log(www.downloadHandler.text);
    }

    public void OnBtnConnect()
    {
        StartCoroutine(DBPost(Http + ConnectUrl, TEXTINPUT.text));
    }

    public void OnBtnDisConnect()
    {
        StartCoroutine(DBPost(Http + DisConnectUrl, TEXTINPUT.text));
    }

    IEnumerator UserPost(string Url, string User)
    {
        WWWForm form = new WWWForm();
        form.AddField("username", User);

        UnityWebRequest www = UnityWebRequest.Post(Url, form);

        yield return www.SendWebRequest();

        Debug.Log(www.downloadHandler.text);
    }

    public void OnBtnSelect()
    {
        StartCoroutine(UserPost(Http + UserSelectUrl, TEXTUSER.text));
    }
}
