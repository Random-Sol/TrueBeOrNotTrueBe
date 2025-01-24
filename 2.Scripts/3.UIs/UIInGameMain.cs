using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class UIInGameMain : MonoBehaviour
{
    AIPlayer AIPlayerObj;
    Image RunImage;
    Color RunImageBaseColor;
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
        Debug.Log("Attack Button Clicked");
        AIPlayerObj.IsAttack = true;
    }

    public void OnClickSkill1()
    {
        AIPlayerObj.IsSkill1 = true;
    }

    public void OnClickPotion()
    {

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
        Debug.Log(Shared.SharedTableManager.StageInfo.Get(1).Index);

    }

    public void OnClickRun()
    {
        if (AIPlayerObj.IsRun == true)
        {
            AIPlayerObj.IsRun = false;
        }
        else
        {
            AIPlayerObj.IsRun = true;
        }

        if (AIPlayerObj.IsRun)
        {
            RunImage.color = Color.black;
        }
        else
        {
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
