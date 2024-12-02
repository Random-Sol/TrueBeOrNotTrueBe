using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DefineEnums;
using UnityEngine.UI;

public class UIResultWnd : MonoBehaviour
{
    const float CountingTime = 3.0f;


    [SerializeField] ScrollRect ScrollView;
    [SerializeField] Text TextTotalScore;

    int Totalscore;
    bool IsStart;
    float NowScore;


    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void Open(Dictionary<INSECTTYPE, int> countInfos)
    {
        Totalscore = 0;
        GameObject prefabBoard = Shared.ResourcePoolManager.GetPrefabUIFromType(UITYPE.UITYPE_Boardbar);
        RectTransform content = ScrollView.content;
        foreach (INSECTTYPE key in countInfos.Keys)
        {
            GameObject go = Instantiate(prefabBoard, content);
            ScoreBoard board = go.GetComponent<ScoreBoard>();
            Sprite icon = Shared.ResourcePoolManager.GetIconFromType(key);
            board.InitData(icon, key, countInfos[key]);
            Totalscore += board._getScore;
        }
        TextTotalScore.text = ("0");
        IsStart = true;

        StartCoroutine(SetScore());
    }

    public void ClickGoQuitButton()
    {
        Debug.Log("종료");
#if UNITY_EDITOR              
        UnityEditor.EditorApplication.isPlaying = false; 
#else
        Application.Quit(); // 에디터상에서는 확인불가능
#endif

    }

    IEnumerator SetScore()
    {
        WaitForSeconds deltatime = new WaitForSeconds(Time.deltaTime);
        while (IsStart)
        {
            NowScore += Totalscore * (Time.deltaTime / CountingTime);
            if (NowScore >= Totalscore)
            {
                NowScore = Totalscore;
                IsStart = false;
            }
            TextTotalScore.text = ((int)NowScore).ToString();
            yield return deltatime;
        }

        yield return null;
    }
}
