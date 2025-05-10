using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public enum eButton
{
    PausedButton = 0,
    InventoryButton ,
    MinimapBotton,
    CharinfoButton,
    MissionBoutton,
    AttackButton,
    Skill1Button,
    PotionButton,
    RunButton,
    JumpButton,
}

public class UIInGameMain : MonoBehaviour
{
    [SerializeField] Button[] buttons;
    AIPlayer AIPlayerObj;
    Image RunImage;
    Color RunImageBaseColor;
    UIQuestBox QuestBox;
    UIQuestWindow QuestWindow;
    public Canvas MainCanvas { get; private set; }

    private void Awake()
    {
        MainCanvas = GetComponent<Canvas>();
    }
    void Start()
    {
        AIPlayerObj = Shared.SharedIngameManager.AIPlayerObj;
        RunImage = GameObject.Find("RunImage").GetComponent<Image>();
        RunImageBaseColor = RunImage.color;
    }

    public void OnClickPaused()
    {
        Time.timeScale = 0f;
        Shared.SharedUIManager.Get<UIPaused>(eINGAMEUINAME.eINGAMEUINAME_UIPAUSED).Open();
    }

    public void OnClickAttack()
    {
        AIPlayerObj.IsAttack = true;
    }

    public void OnClickSkill1()
    {
        AIPlayerObj.IsSkill1 = true;
    }

    public void OnClickPotion()
    {
        if (AIPlayerObj.PotionCount > 0 )
        {

        }
    }

    public void OnClickInventory()
    {
        Inventory inventoryManager = Shared.SharedUIManager.Get<Inventory>(eINGAMEUINAME.eINGAMEUINAME_UIINVENTORTY);
        inventoryManager.Open();
    }
    public void OnClickMiniMap()
    {
        UIMiniMapWnd wnd = Shared.UIManager.Get<UIMiniMapWnd>(eINGAMEUINAME.eINGAMEUINAME_MINIMAPWINDOW);

        wnd.Open(Shared.SharedTableManager.StageInfo.Get(1).StageName);
    }
    public void OnClickCharInfo()
    {
        UICharInfoWindow wnd = Shared.UIManager.Get<UICharInfoWindow>(eINGAMEUINAME.eINGAMEUINAME_CHARINFOWINDOW);

        wnd.Open();
    }

    public void OnClickQuestWindow()
    {
        QuestBox = Shared.SharedUIManager.Get<UIQuestBox>(DefineEnums.eINGAMEUINAME.eINGAMEUINAME_QUESTBOX);
        QuestWindow = Shared.SharedUIManager.Get<UIQuestWindow>(DefineEnums.eINGAMEUINAME.eINGAMEUINAME_QUESTWINDOW);
        QuestWindow.gameObject.SetActive(!QuestWindow.gameObject.activeSelf);
        //QuestBox.transform.SetParent(QuestWindow.QuestContentTransform, false);

        //QuestWindow.ClearQuestBoxes();
        if (QuestWindow.gameObject.activeSelf == true)
        {
            buttons[(int)eButton.MissionBoutton].image.sprite = Shared.SharedSceneManager.GetSpriteAtlas("IconAtlas", "Crosshair_27");
            //QuestBox.Open();
            //TableQuestInfo.Info questInfo = Shared.SharedTableManager.QuestInfo.Get(Shared.SharedIngameManager.NowStageNum);
            //QuestBox.Initialize(questInfo, Shared.SharedIngameManager.QuestManagerObj.GetCurrentProgress(questInfo.Index));
            
            List<TableQuestInfo.Info> stageQuests = Shared.SharedIngameManager.QuestManagerObj.ActiveQuests;
            //SharedTableManager.QuestInfo.GetQuestsFromStage(Shared.SharedIngameManager.NowStageNum); // 현재 스테이지의 모든 퀘스트 가져오기
            List<UIQuestBox> boxes = QuestWindow.QuestBoxList;
            foreach (UIQuestBox box in boxes)
            {
                box.transform.SetParent(QuestWindow.QuestContentTransform, false);
                box.Open();
                //newQuestBox.Initialize(questInfo, Shared.SharedIngameManager.QuestManagerObj.GetCurrentProgress(questInfo.Index));
            }
        }
        else
        {
            buttons[(int)eButton.MissionBoutton].image.sprite = Shared.SharedSceneManager.GetSpriteAtlas("IconAtlas", "White Book 2");
            QuestBox.Close();
        }
    }

    public void OnClickRun()
    {
        if (AIPlayerObj.IsRun == true)
        {
            AIPlayerObj.IsRun = false;
            RunImage.color = Color.black;
        }
        else
        {
            AIPlayerObj.IsRun = true;
            RunImage.color = RunImageBaseColor;
        }
    }

    public void OnClickJump()
    {
        AIPlayerObj.IsJump = true;
    }

    public void OnFrontViewBotton()
    {
        ResetCameraToPlayerForward();
    }

    public void ResetCameraToPlayerForward()
    {
        if (Shared.IngameManager.PlayerObj.IsManualCameraControl == false)
            Shared.IngameManager.PlayerObj.IsManualCameraControl = true;
        else
            Shared.IngameManager.PlayerObj.IsManualCameraControl = false;
        //if (Shared.IngameManager.PlayerObj != null && Shared.IngameManager.PlayerObj.ActionCamaraObject != null)
        //{
        //    Transform playerTransform = Shared.IngameManager.PlayerObj.transform;
        //    Transform cameraTransform = Shared.IngameManager.PlayerObj.ActionCamaraObject.transform;

        //    UICameraRot uiCameraRotObj = GameObject.Find("CamRotator").GetComponent<UICameraRot>();
        //    uiCameraRotObj.TargetRotation = Quaternion.Euler(new Vector3(cameraTransform.rotation.eulerAngles.x, playerTransform.rotation.eulerAngles.y, 0));
        //    Quaternion currentRotation = uiCameraRotObj.CamPivot.rotation;
        //    uiCameraRotObj.XAngle = currentRotation.eulerAngles.x;
        //    uiCameraRotObj.YAngle = currentRotation.eulerAngles.y;
        //}
    }
}
