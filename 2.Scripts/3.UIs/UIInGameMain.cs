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

    }

    public void OnClickPotion()
    {

    }

    public void OnClickInventory()
    {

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
        if (Shared.IngameManager.PlayerObj != null && Shared.IngameManager.PlayerObj.ActionCamaraObject != null)
        {
            //Shared.IngameManager.PlayerObj.IsManualCameraControl = true;
            //Transform playerTransform = Shared.IngameManager.PlayerObj.transform;
            //Transform cameraTransform = Shared.IngameManager.PlayerObj.ActionCamaraObject.transform;

            //Vector3 playerForward = playerTransform.forward; // 플레이어의 앞 방향 벡터 계산
            //Vector3 cameraToPlayer = playerTransform.position - cameraTransform.position; // 카메라의 현재 위치에서 플레이어 위치까지의 벡터

            //Vector3 targetPosition = Shared.IngameManager.PlayerObj.transform.position - cameraTransform.forward * 2/* 카메라거리*/ + new Vector3(0, 2/*OffSetVector3.y*/, 0);

            ////float distanceToPlayer = cameraToPlayer.magnitude;  // 카메라와 플레이어 사이의 거리 유지
            ////Vector3 newCameraPosition = playerTransform.position - playerForward * distanceToPlayer;  // 새로운 카메라 위치 계산 (플레이어 뒤쪽)
            ////newCameraPosition.y = cameraTransform.position.y; // 카메라 y 위치 유지

            //cameraTransform.position = targetPosition; // 카메라 위치 및 회전 설정
            //cameraTransform.LookAt(playerTransform);
            Transform playerTransform = Shared.IngameManager.PlayerObj.transform;
            Transform cameraTransform = Shared.IngameManager.PlayerObj.ActionCamaraObject.transform;

            //Vector3 cameraPosition = playerTransform.position - playerTransform.forward * 2f + Vector3.up * 2f;  // 2카메라거리 유닛 위로 2 OffSetVector3
            //cameraTransform.position = cameraPosition; // 플레이어 뒤쪽과 약간 위에 카메라 위치 설정

            //Vector3 lookAtPoint = playerTransform.position + Vector3.up * 2f; // 플레이어의 머리 위쪽을 바라보도록 설정
            //cameraTransform.LookAt(lookAtPoint);B
            UICameraRot uiCameraRotObj = GameObject.Find("CamRotator").GetComponent<UICameraRot>();
            uiCameraRotObj.TargetRotation = Quaternion.Euler(new Vector3(cameraTransform.rotation.eulerAngles.x, playerTransform.rotation.eulerAngles.y, 0));
            Quaternion currentRotation = uiCameraRotObj.CamPivot.rotation;
            uiCameraRotObj.XAngle = currentRotation.eulerAngles.x;
            uiCameraRotObj.YAngle = currentRotation.eulerAngles.y;
            //UICameraRotObj.TargetRotation = Quaternion.Euler(lookAtPoint);
        }
    }

}
