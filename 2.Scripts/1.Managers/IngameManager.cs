using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;
using System.Threading;
using static UnityEngine.ParticleSystem;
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

    Player Player;
    AIPlayer AIPlayer;
    ActionCamaraObj ActionCamera;
    PhotonView PlayerPhotonView;

    public WeaponManager PlayerWeaponManager { get; private set; }
    public Transform[] StartingPoint { get; private set; }
    public ItemManager ItemManager { get; private set; }
    // UI
    public UIActionText UIActionText { get; private set; }
    UIStateMessageBox UiStateMsgBox;
    UITimerBox UiTimer;
    Inventory InventoryManager;
    GameObject PlayerGameObj;

    public Player PlayerObj { get { return Player; } }
    public AIPlayer AIPlayerObj { get { return AIPlayer; } }
    public PhotonView PlayerPhotonViewObj { get { return PlayerPhotonView; } }
    public eINGAMESTATE CurrentState { get { return NowGameState; } }
    public GameObject ItemRootObj { get { return ItemManager.ItemRoot.gameObject; } }
    public GameObject InventoryRootObj { get { return ItemManager.InventoryRoot.gameObject; } }
    public GameObject DropRootObj { get { return ItemManager.DroppedItemRoot.gameObject; } }

    void Awake()
    {
        if (Shared.IngameManager == null)
            Shared.IngameManager = this;
        //
        GameObject itemManagerObj = new GameObject("ItemManager");
        itemManagerObj.transform.SetParent(transform);
        ItemManager = itemManagerObj.AddComponent<ItemManager>();
        //
    }

    void Start() // 
    {
        
    }

    void Update()
    {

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
        //TableBase tBase = Shared.SharedGameTableManager.Get(TableName.StageInfoTalbe);
        //int spawnEndmyIndex = tBase.ToI(_Index, StageInfoTalbe.Index.CharInfoIndex.ToString());
        int spawnEndmyIndex = Shared.SharedTableManager.MonsterInfo.Get(2).Index; // 뮤탄트

        EnemyFactoryManagerList = GameObject.FindObjectsOfType<EnemyFactoryManager>(); // 복수형으로 받아올 수 있다.
        for (int n = 0; n < EnemyFactoryManagerList.Length; n++)
        {
            EnemyFactoryManagerList[n].InitSet(spawnEndmyIndex);
            
        }

        //ProgType = (eGAMEPROGTYPE)System.Enum.Parse(typeof(eGAMEPROGTYPE), tBase.ToS(_Index, StageInfoTalbe.Index.progType.ToString())); // 이름을가지고 Enum을 받아올수 있는 방법
        //Param1 = tBase.ToI(_Index, StageInfoTalbe.Index.Phase1Coundition.ToString());
        //Param2 = tBase.ToI(_Index, StageInfoTalbe.Index.Phase2Coundition.ToString());
        //StageName = tBase.ToS(_Index, StageInfoTalbe.Index.StageName.ToString());

        ProgType = (eGAMEPROGTYPE)System.Enum.Parse(typeof(eGAMEPROGTYPE), Shared.SharedTableManager.StageInfo.Get(_Index).ProgType); // 이름을가지고 Enum을 받아올수 있는 방법
        Param1 = Shared.SharedTableManager.StageInfo.Get(_Index).Phase1Coundition;
        Param2 = Shared.SharedTableManager.StageInfo.Get(_Index).Phase2Coundition;
        StageName = Shared.SharedTableManager.StageInfo.Get(_Index).StageName;
        
    }

    // public
    public void InitializeGame(int _StageNum)
    {
        NowGameState = eINGAMESTATE.eINGAMESTATE_INITIALIZE;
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
        Player.InitSetData("홍길동", 1, box);
        if (AIPlayer != null)
        {
            AIPlayer.Init();
        }
        
        
        //

        // 테스트
        //MapExamineCamera(); 카메라무빙하는거
        PlayGame(); // 테스트때문에 바로 플레이

        StartCoroutine(StartingGame());
        //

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
            EnemyFactoryManagerList[n].DestroySpawnObj();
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

    }

    public void ResultGame()
    {
        NowGameState = eINGAMESTATE.eINGAMESTATE_RESULT;
    }

    IEnumerator StartingGame()
    {
        WaitForSeconds deltatime = new WaitForSeconds(Time.deltaTime);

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

                        if (NowPhaseNumber == 1)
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
                    if (CheckTime >= 1.4f)
                    {
                        ResultGame();
                    }
                    break;
                case eINGAMESTATE.eINGAMESTATE_RESULT:
                    break;
            }
            yield return deltatime;
        }


        yield return null;
    }

    public void AddKill()
    {
        switch (ProgType)
        {
            case eGAMEPROGTYPE.eGAMEPROGTYPE_KILLCOUNT:
                NowParameter++;
                break;
        }
    }
}
