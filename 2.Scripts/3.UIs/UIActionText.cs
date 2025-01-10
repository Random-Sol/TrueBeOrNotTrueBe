using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.UI;

public class UIActionText : MonoBehaviour
{
    [SerializeField]
    private float range;  // 아이템 습득이 가능한 최대 거리

    private bool pickupActivated = false;  // 아이템 습득 가능할시 True 

    private RaycastHit hitInfo;  // 충돌체 정보 저장

    [SerializeField]
    private LayerMask layerMask;  // 특정 레이어를 가진 오브젝트에 대해서만 습득할 수 있어야 한다.

    public Text AactionText;  // 행동을 보여 줄 텍스트
    private Inventory InventoryManager;
    private void Start()
    {
        AactionText = GetComponent<Text>();
        InventoryManager = Shared.SharedInventory;
    }

    void Update()
    {

        
    }

    public void TryAction()
    {
        if (Input.GetKeyDown(KeyCode.E) && pickupActivated)
        {
            CheckItem();
            PickUpItem();
        }
    }

    public void CheckItem()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out hitInfo, range, layerMask))
        {
            if (hitInfo.transform.CompareTag("Weapon") || hitInfo.transform.CompareTag("Consumption") || hitInfo.transform.CompareTag("ETC"))
            {
                ItemInfoAppear();
            }
            else
            {
                ItemInfoDisappear();
            }
        }
        else
        {
            ItemInfoDisappear();
        }
    }

    private void PickUpItem()
    {
        if (hitInfo.transform != null && pickupActivated)
        {
            string itemName = hitInfo.transform.name.Replace("(Clone)", "");
            // CSV 테이블에서 아이템 이름으로 인덱스 찾기
            TableItemInfo.Info itemInfo = Shared.SharedTableManager.ItemInfo.GetByName(itemName); // 나중에 바꿔야할듯
            if (InventoryManager == null)
                InventoryManager = Shared.SharedInventory;
            Debug.Log(itemInfo + "   " + itemInfo.Idx);
            if (itemInfo != null && InventoryManager.AddItem(itemInfo.Idx))
            {
                Debug.Log(itemName + "을 획득했습니다.");
                //Destroy(hitInfo.transform.gameObject);
                hitInfo.transform.SetParent(Shared.SharedIngameManager.InventoryRootObj.transform, false);
                hitInfo.transform.gameObject.SetActive(false);
                ItemInfoDisappear();
            }
            else
            {
                Debug.Log("인벤토리가 가득 찼습니다.");
            }
        }
    }

    private void ItemInfoAppear()
    {
        pickupActivated = true;
        AactionText.gameObject.SetActive(true);
        AactionText.text = hitInfo.transform.name.Replace("(Clone)", "") + " 획득 ";

    }

    private void ItemInfoDisappear()
    {
        
        pickupActivated = false;
        AactionText.gameObject.SetActive(false);
    }

    //private void CanPickUp()
    //{
    //    if (pickupActivated)
    //    {
    //        if (hitInfo.transform != null)
    //        {
    //            Debug.Log(hitInfo.transform.GetComponent<GameObject>().name.Replace("(Clone)", "") + " 획득 했습니다.");  // 인벤토리 넣기
    //            Destroy(hitInfo.transform.gameObject);
    //            ItemInfoDisappear();
    //        }
    //    }
    //}
}

