using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;
using Photon.Pun;


public class IngameManager : MonoBehaviour
{
    EnemyFactoryManager[] EnemyFactoryManagerList;

    eINGAMESTATE NowGameState;
    float CheckTime;
    float PlayTime;
    eGAMEPROGTYPE ProgType;
    int Param1;
    int Param2;
    int NowPhaseNumber;
    string StageName;
    public int NowParameter { get; private set; }
    public int NowStageNum { get; private set; }

    Player Player;
    AIPlayer AIPlayer;
    ActionCamaraObj ActionCamera;
    PhotonView PlayerPhotonView;
	public Dictionary<eMONSTERTYPE, int> KilCountByMonster { get; private set; }
	public QuestManager QuestManagerObj { get; private set; }
    public WeaponManager PlayerWeaponManager { get; private set; }
    public Transform[] StartingPoint { get; private set; }
    public ItemManager ItemManager { get; private set; }
    // UI
    public UIActionText UIActionText { get; private set; }
    UIStateMessageBox UiStateMsgBox;
    UITimerBox UiTimer;
    Inventory InventoryManager;
    GameObject PlayerGameObj;
    GameObject TargetPoint;

    public Player PlayerObj { get { return Player; } }
    public AIPlayer AIPlayerObj { get { return AIPlayer; } set { AIPlayer = value; } }
    public PhotonView PlayerPhotonViewObj { get { return PlayerPhotonView; } }
    public eINGAMESTATE CurrentState { get { return NowGameState; } }
    public GameObject ItemRootObj { get { return ItemManager.ItemRoot.gameObject; } }
    public GameObject InventoryRootObj { get { return ItemManager.InventoryRoot.gameObject; } }
    public GameObject DropRootObj { get { return ItemManager.DroppedItemRoot.gameObject; } }

    public bool IsInit { get; set; }

    public EnemyFactoryManager[] EnemyFactoryManagerObj { get { return EnemyFactoryManagerList; } }
	void Awake()
    {
        if (Shared.IngameManager == null)
            Shared.IngameManager = this;
        //
        GameObject itemManagerObj = new GameObject("ItemManager");
        itemManagerObj.transform.SetParent(transform);
        ItemManager = itemManagerObj.AddComponent<ItemManager>();
		//
		DontDestroyOnLoad(this);
    }
    
    void LateUpdate()
    {
        if (Shared.IngameManager.CurrentState != eINGAMESTATE.eINGAMESTATE_PLAY)
        {
            return;
        }
        if (UIActionText == null)
        {
           
            Debug.Log(UIActionText);
        }
        UIActionText.CheckItem();
        UIActionText.TryAction();
    }

    bool CheckCondition()
    {
        if (Player.IsDead == true)
        {
            return true;
        }

        switch (ProgType)
        {
            case eGAMEPROGTYPE.eGAMEPROGTYPE_KILLCOUNT:
                if (NowPhaseNumber == 1)
                {
                    if (NowParameter >= Param1)
                    {
                        return true;
                    }
                }
                else if(NowPhaseNumber == 2)
                {
                    if (NowParameter >= Param2)
                    {
                        return true;
                    }
                }
                break;
        }
        return false;
    }    

    void SettingStageProg(int _Index)
    {
        int spawnEndmyIndex = Shared.SharedTableManager.MonsterInfo.Get(2).Index; // 뮤탄트

        EnemyFactoryManagerList = GameObject.FindObjectsOfType<EnemyFactoryManager>(); // 복수형으로 받아올 수 있다.
        for (int n = 0; n < EnemyFactoryManagerList.Length; n++)
        {
            EnemyFactoryManagerList[n].InitSet(spawnEndmyIndex);
        }
        ProgType = (eGAMEPROGTYPE)System.Enum.Parse(typeof(eGAMEPROGTYPE), Shared.SharedTableManager.StageInfo.Get(_Index).ProgType); // 이름을가지고 Enum을 받아올수 있는 방법
        Param1 = Shared.SharedTableManager.StageInfo.Get(_Index).Phase1Coundition;
        Param2 = Shared.SharedTableManager.StageInfo.Get(_Index).Phase2Coundition;
        StageName = Shared.SharedTableManager.StageInfo.Get(_Index).StageName;
    }

    // public
    public void InitializeGame(int _StageNum) // 코루틴으로만들어서 로딩으로
    {
        //Shared.UIManager.InitScene();
        //Shared.SharedUIManager.SetInitInGameUI();
        //Shared.SharedActionCamaraObj.Init();

		IsInit = false;

        NowGameState = eINGAMESTATE.eINGAMESTATE_INITIALIZE;
        NowStageNum = _StageNum;
        ItemManager.Initialize();
        PlayerFactroy playerFactroy = new PlayerFactroy();
        PlayerFactroy.InitializeSpawnPoints();
        
        PlayTime = 0;
        NowPhaseNumber = 1;
        NowParameter = 0;
        
        SettingStageProg(_StageNum);

        PlayerGameObj = playerFactroy.CreateObj(1,"");
        Player = PlayerGameObj.GetComponent<Player>();
        AIPlayer = PlayerGameObj.GetComponent<AIPlayer>();
        PlayerPhotonView = PlayerGameObj.GetComponent<PhotonView>();
        PlayerGameObj.GetComponent<PhotonTransformView>();
        PlayerWeaponManager = new WeaponManager();
        //
        QuestManagerObj = new QuestManager();
        QuestManagerObj.InitializeStageQuests(_StageNum);
        
        //
        Player.ActionCamaraObject = Camera.main.GetComponent<ActionCamaraObj>();
        //Camera.main.GetComponent<UIActionController>();
        GameObject go = GameObject.FindGameObjectWithTag("CameraPositionList");

        UIMiniInfoBox box = Shared.UIManager.Get<UIMiniInfoBox>(eINGAMEUINAME.eINGAMEUINAME_MINIINFOBOX);
        Player.ActionCamaraObject.SetPositions(go.transform);
        UiStateMsgBox = Shared.UIManager.Get<UIStateMessageBox>(eINGAMEUINAME.eINGAMEUINAME_STATEMESSAGEBOX);
        UiTimer = Shared.UIManager.Get<UITimerBox>(eINGAMEUINAME.eINGAMEUINAME_TIMERBOX);
        UIActionText = Shared.SharedUIManager.Get<UIActionText>(eINGAMEUINAME.eINGAMEUINAME_UIITEMINFOTEXT);
        InventoryManager = Shared.SharedUIManager.Get<Inventory>(eINGAMEUINAME.eINGAMEUINAME_UIINVENTORTY);
        //
        string realName = "Guest";

        if (Shared.LoginManager != null && !string.IsNullOrEmpty(Shared.LoginManager.GetLoggedInID()))
        {
            realName = Shared.LoginManager.GetLoggedInID();
        }
        else if (Photon.Pun.PhotonNetwork.InRoom) // 만약 이미 방에 들어와 있다면
        {
            realName = Photon.Pun.PhotonNetwork.NickName;
        }

        Player.InitSetData(realName, 1, box);
        if (AIPlayer != null) { AIPlayer.Init(); }
        //

        // 테스트
        //MapExamineCamera(); 카메라무빙하는거
        NowGameState = eINGAMESTATE.eINGAMESTATE_PLAY; // 테스트때문에 바로 플레이

        StartCoroutine(StartingGame());
        Shared.SharedMainCamera.ZoomEndStage(0.2f,0.5f,0.2f,0.2f,0.2f, gameObject.transform.position);
        //

        IsInit = true;  
        //yield return null;
    }

    public void MapExamineCamera()
    {
        
        NowGameState = eINGAMESTATE.eINGAMESTATE_MAPEXAMINECAMERA;
        //
        //UIMiniInfoBox box = Shared.UIManager.Get<UIMiniInfoBox>(InGameUIName.MiniInfoBox); // 2024.11.30
        //Player.InitSetData("홍길동", 1, BetweenPhaseMovePointList, box);
        //
        UiStateMsgBox.Open("Ready...");
    }

    public void ReadyGame()
    {
        NowGameState = eINGAMESTATE.eINGAMESTATE_READY;

        UiStateMsgBox.Open("Ready...");
    }

    public void StartGame()
    {
        NowGameState = eINGAMESTATE.eINGAMESTATE_START;



        UiStateMsgBox.Open("Start!!");
        CheckTime = 0;
    }
    

    public void PlayGame()
    {
        NowGameState = eINGAMESTATE.eINGAMESTATE_PLAY;
        

        UiStateMsgBox.Close();
        CheckTime = 0;
    }

    public void InterMissionGmae()
    {
        NowGameState = eINGAMESTATE.eINGAMESTATE_INTERMISSION;

        UiStateMsgBox.Open("Wait!!!");
        NowParameter = 0;

        for (int n = 0; n < EnemyFactoryManagerList.Length; n++)
        {
            EnemyFactoryManagerList[n].StopSpawnObj();
        }

        Player.StatMovement();
    }

    public void EndGmae()
    {
        NowGameState = eINGAMESTATE.eINGAMESTATE_END;

        if (Player.IsDead)
        {
            UiStateMsgBox.Open("YOU DIE...");
        }
        else
            UiStateMsgBox.Open("Stage Clear!!");
    }

    public void ResultGame()
    {
        NowGameState = eINGAMESTATE.eINGAMESTATE_RESULT;
        UiStateMsgBox.Close();

		UIResultBox resultBox = Shared.UIManager.Get<UIResultBox>(eINGAMEUINAME.eINGAMEUINAME_RESULTBOX);
        resultBox.Open();
	}

	IEnumerator StartingGame()
    {
        while (NowGameState != eINGAMESTATE.eINGAMESTATE_RESULT)
        {
            switch (NowGameState)
            {
                case eINGAMESTATE.eINGAMESTATE_INITIALIZE:
                    break;
                case eINGAMESTATE.eINGAMESTATE_MAPEXAMINECAMERA:
                    break;
                case eINGAMESTATE.eINGAMESTATE_READY:
                    break;
                case eINGAMESTATE.eINGAMESTATE_START:
                    CheckTime += Time.deltaTime;
                    if (CheckTime >= 1.4f)
                    {
                        PlayGame();
                    }
                    break;
                case eINGAMESTATE.eINGAMESTATE_PLAY:
                    PlayTime += Time.deltaTime;
                    UiTimer.OpenBox(PlayTime);
                    if (CheckCondition())
                    {
                        if (Player.IsDead)
                        {
                            EndGmae();
                        }
                        else if (NowPhaseNumber == 1)
                        {
                            InterMissionGmae();
                        }
                        else
                        {
                            EndGmae();
                        }
                    }
                    break;
                case eINGAMESTATE.eINGAMESTATE_INTERMISSION:
                    break;
                case eINGAMESTATE.eINGAMESTATE_END:
                    CheckTime += Time.deltaTime;
                    if (CheckTime >= 5f)
                    {
                        ResultGame();
                    }
                    break;
                case eINGAMESTATE.eINGAMESTATE_RESULT:

                    break;
            }
            yield return null;
        }

        yield return null;
    }


    public void AddKill(eMONSTERTYPE _Type)
    {
        if (KilCountByMonster == null)
        {
            KilCountByMonster = new Dictionary<eMONSTERTYPE, int>();
            for (int i = 1; i < (int)eMONSTERTYPE.MaxCount; i++)
            {
                KilCountByMonster[(eMONSTERTYPE)i] = 0;
            }
        }
        //switch (ProgType)
        //{
        //    case eGAMEPROGTYPE.eGAMEPROGTYPE_KILLCOUNT:
        //        NowParameter++;
        //        break;
        //}
        switch(_Type)
        {
            case eMONSTERTYPE.eMONSTERTYPE_MUTANT:
                KilCountByMonster[eMONSTERTYPE.eMONSTERTYPE_MUTANT]++;
                NowParameter++;
                break;
            case eMONSTERTYPE.eMONSTERTYPE_ZOMBIE1:
                KilCountByMonster[eMONSTERTYPE.eMONSTERTYPE_ZOMBIE1]++;
                NowParameter++;
                break;
        }

        QuestManagerObj.UpdateQuestProgress((int)eQUESTTYPE.eQUESTTYPE_KILL_MONSTER, 1);
    }

}