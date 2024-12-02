using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using static DefineEnums;
using static Shared;

public class InGameManager : MonoBehaviour
{
    float GameTime = 10f;

    SpawnFactory Factory;

    Dictionary<INSECTTYPE, int> KillCountInfos;
    EGAMESTATE Currentstate;
    float CheckTime;

    //
    void Start()
    {
        InitializeDate();
    }
    //

    void Awake()
    {
        Shared.InGameManager = this;
    }

    public void PlayGame()
    {
        Currentstate = EGAMESTATE.EGAMESTATE_Play;
        Shared.SharedUIManager.Get<UITimer>(UITYPE.UITYPE_Timer).Open(GameTime);
        Shared.SharedUIManager.Get<KillCountingBox>(UITYPE.UITYPE_KillCountingBox).Open();

        StartCoroutine(GameStart());
    }


    public void ResultGame()
    {
        Currentstate = EGAMESTATE.EGAMESTATE_Result;
        Factory.StopSpawn();

        Monster[] allBug = GameObject.FindObjectsOfType<Monster>(); // 1개만 있으면 Object이고 전부를 불러올꺼면 Objcets이다.
        foreach (Monster bug in allBug)
        {
            Destroy(bug.gameObject); //bug만 지우면 안된다. 게임오브젝트를 지워야한다.
        }

        Shared.SharedUIManager.Get<UIResultWnd>(UITYPE.UITYPE_ResultWindow).Open(KillCountInfos);
    }

    public void InitializeDate()
    {
        Factory = GetComponent<SpawnFactory>();

        CheckTime = 0;

        Factory.IniteDate();
        Factory.StartSpawn();

        KillCountInfos = new Dictionary<INSECTTYPE, int>();

        KillCountInfos.Add((INSECTTYPE.INSECTTYPE_YellowSpider), 0);
        PlayGame();

        
    }
    
    public void AddKillCount(INSECTTYPE _Type)
    {

        if (KillCountInfos.ContainsKey(_Type))
        {
            KillCountInfos[_Type]++;
        }

        Shared.SharedUIManager.Get<KillCountingBox>(UITYPE.UITYPE_KillCountingBox).SetCounting(_Type, KillCountInfos[_Type]);
    }

    IEnumerator GameStart()
    {
        WaitForSeconds deltatime = new WaitForSeconds(Time.deltaTime);
        
        while (GameTime >= 0)
        {
            GameTime -= Time.deltaTime;
            yield return deltatime;
        }

        ResultGame();

        yield return null;
    }
}
//팩토리패턴 매니져 패턴 공부해오기
