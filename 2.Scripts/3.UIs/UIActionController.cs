//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;

//public class UIActionController : MonoBehaviour
//{
//    [SerializeField]
//    private float range;  // 아이템 습득이 가능한 최대 거리

//    private bool pickupActivated = false;  // 아이템 습득 가능할시 True 

//    private RaycastHit hitInfo;  // 충돌체 정보 저장

//    [SerializeField]
//    private LayerMask layerMask;  // 특정 레이어를 가진 오브젝트에 대해서만 습득할 수 있어야 한다.

//    [SerializeField]
//    private Text actionText;  // 행동을 보여 줄 텍스트

//    void Update()
//    {
        
//        CheckItem();
//        TryAction();
//    }

//    private void TryAction()
//    {
//        if (Input.GetKeyDown(KeyCode.E))
//        {
//            CheckItem();
//            //CanPickUp();
//        }
//    }

//    private void CheckItem()
//    {
//        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
//        if (Physics.Raycast(ray, out hitInfo, range, layerMask))
//        {
//            if (hitInfo.transform.tag == "Weapon")
//            {
//                ItemInfoAppear();
//            }
//        }
//        else
//            ItemInfoDisappear();
//    }

//    private void ItemInfoAppear()
//    {
//        pickupActivated = true;
//        actionText.gameObject.SetActive(true);
//        actionText.text = hitInfo.transform.name.Replace("(Clone)", "") + " 획득 ";

//    }

//    private void ItemInfoDisappear()
//    {
//        pickupActivated = false;
//        actionText.gameObject.SetActive(false);
//    }

//    //private void CanPickUp()
//    //{
//    //    if (pickupActivated)
//    //    {
//    //        if (hitInfo.transform != null)
//    //        {
//    //            Debug.Log(hitInfo.transform.GetComponent<GameObject>().name.Replace("(Clone)", "") + " 획득 했습니다.");  // 인벤토리 넣기
//    //            Destroy(hitInfo.transform.gameObject);
//    //            ItemInfoDisappear();
//    //        }
//    //    }
//    //}
//}

