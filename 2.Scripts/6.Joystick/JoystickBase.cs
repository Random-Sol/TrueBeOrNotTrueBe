using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Windows;

public class JoystickBase : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public bool enableMobile = false;

    [SerializeField] private RectTransform HandleTransform;     // 움직이는 핸들
    [SerializeField] private RectTransform BackGroundTransform; // 핸들이 움직이는 범위
    [SerializeField] private float HandleRange = 120f; // 핸들의 움직임 범위

    public Vector2 InputVector; 
    private Player PlayerObj;
    private AIPlayer AIPlayerObj;
    private bool IsDrag;  //드래그 시작
    public bool IsDragObj { get { return IsDrag; } }

    private void Start()
    {
        BackGroundTransform = GetComponent<RectTransform>();
        PlayerObj = Shared.SharedIngameManager.PlayerObj;
        AIPlayerObj = Shared.SharedIngameManager.AIPlayerObj;
        IsDrag = false;
    }

    private void Update()
    {
        //if (IsDrag)
        //{
        //    PlayerObj.transform.Translate(new Vector3(InputVector.x, 0, InputVector.y) * Time.deltaTime * 2); // 테스트
        //}
         
    }

    public void OnBeginDrag(PointerEventData _EventData) // 드래그 시작
    {
        DragEvent(_EventData);
    }

    public void OnDrag(PointerEventData _EventData) // 드래그 중
    {
        DragEvent(_EventData);
    }

    public void OnEndDrag(PointerEventData _EventData) // 드래그 끝날때
    {
        IsDrag = false;
        InputVector = Vector3.zero;
        HandleTransform.anchoredPosition = Vector2.zero;  // 놓을때 0,0으로 
    }

    public void DragEvent(PointerEventData _EventData)
    {
        IsDrag = true;
        Vector2 inputPos = _EventData.position - BackGroundTransform.anchoredPosition; // 위치 찾을때 컨트롤 오브젝트 기준으로  입력데이터 - background해서 중앙점이 0
        Vector2 rangeDir = inputPos.magnitude < HandleRange ? inputPos : inputPos.normalized * HandleRange;  // 레버 행동제한

        HandleTransform.anchoredPosition = rangeDir;

        InputVector = rangeDir.normalized;


        //Debug.Log("OnBegin : eventData.position :" + _EventData.position + "\n BackGroundTransform.anchoredPosition =" + BackGroundTransform.anchoredPosition);
        //Debug.Log("inputPos.magnitude :" + inputPos.magnitude +
        //    "\n HandleRange =" + HandleRange +
        //    "\n inputPos =" + inputPos +
        //    "\n inputPos.normalized * HandleRange =" + inputPos.normalized * HandleRange +
        //    "\n rangeDir :" + rangeDir);
    }
}
