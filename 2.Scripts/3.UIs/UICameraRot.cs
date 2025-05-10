using ExitGames.Client.Photon;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UICameraRot : MonoBehaviour, IBeginDragHandler, IDragHandler
{

    public float RotationSpeed = 20f;

    public Transform CamPivot;
    Vector3 BeginPos;
    Vector3 DraggingPos;
    float YAngleTemp;
    float XAngleTemp;
    public Quaternion TargetRotation;
    Button ButtonObj;
    public float XAngle;
    public float YAngle;

    private void Start()
    {
        CamPivot = Shared.SharedIngameManager.PlayerObj.ActionCamaraObject.transform;
    }

    public void OnBeginDrag(PointerEventData _EventData) // 인식할려면 rawimage나 image가 필요함
    {
        BeginPos = _EventData.position;

        XAngle = CamPivot.rotation.eulerAngles.x;
        YAngle = CamPivot.rotation.eulerAngles.y;


        XAngleTemp = XAngle;
        YAngleTemp = YAngle;
    }

    public void OnDrag(PointerEventData _EventData)
    {
        DraggingPos = _EventData.position;
        
        YAngle = YAngleTemp + (DraggingPos.x - BeginPos.x) /** Screen.height / 1440*/ * RotationSpeed * Time.deltaTime; // 디바이스 크기 변화에 대응하기 위해 각 변화량을 Screen.width, Screen.height
        XAngle = XAngleTemp - (DraggingPos.y - BeginPos.y) /** Screen.width / 2960 */ * RotationSpeed * Time.deltaTime;

        if (XAngle > 30 && XAngle < 300)
        {
            XAngle = 30;
        }
        if (XAngle < -30 || (XAngle > 300) &&  XAngle < 330)
        {
            XAngle = 330;
        }
        TargetRotation = Quaternion.Euler(XAngle, YAngle, 0.0f);
        
        
        //CamPivot.rotation = Quaternion.Euler(XAngle, YAngle, 0.0f);
    }

    
}
// Touch로받을때
    //e void GetTouchInput()
    //{
    //    //몇개의 터치가 입력되는가
    //    for (int i = 0; i < Input.touchCount; i++)
    //    {
    //        Touch t = Input.GetTouch(i);
    //        switch (t.phase)
    //        {
    //            case TouchPhase.Began:

    //                if (t.position.x > halfScreenWidth && rightFingerId == -1)
    //                {
    //                    rightFingerId = t.fingerId;
    //                    Debug.Log("오른쪽 손가락 입력");
    //                }
    //                break;

    //            case TouchPhase.Moved:
  
    //                if (!EventSystem.current.IsPointerOverGameObject(i)) //이것을 추가하면 시점 원상태 버튼을 누를 때 화면이 돌아가지 않는다
    //                {
    //                    if (t.fingerId == rightFingerId)
    //                    {

    //                        //수평
    //                        prevPoint = t.position - t.deltaPosition;
    //                        transform.RotateAround(PlayerObj.transform.position, Vector3.up, -(t.position.x - prevPoint.x) * 0.2f);
    //                        prevPoint = t.position;

    //                        //수직
    //                        lookInput = t.deltaPosition * cameraSensitivity * Time.deltaTime;
    //                        cameraPitch = Mathf.Clamp(cameraPitch - lookInput.y, 10f, 35f);
    //                        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0, 0);
    //                    }
    //                }
    //                break;

    //            case TouchPhase.Stationary:

    //                if (t.fingerId == rightFingerId)
    //                {
    //                    lookInput = Vector2.zero;

    //                }
    //                break;

    //            case TouchPhase.Ended:

    //                if (t.fingerId == rightFingerId)
    //                {
    //                    rightFingerId = -1;
    //                    Debug.Log("오른쪽 손가락 끝");

    //                }
    //                break;

    //            case TouchPhase.Canceled:

    //                if (t.fingerId == rightFingerId)
    //                {
    //                    rightFingerId = -1;
    //                    Debug.Log("오른쪽 손가락 끝");

    //                }
    //                break;
    //        }
    //    }
    //}

