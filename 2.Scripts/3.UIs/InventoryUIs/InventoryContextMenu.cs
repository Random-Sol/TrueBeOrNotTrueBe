using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InventoryContextMenu : MonoBehaviour
{
    [SerializeField] private CanvasGroup CanvasGroup;
    [SerializeField] private RectTransform RectTransform;
    [SerializeField] private Button EquipButton;    // 장착 버튼
    [SerializeField] private Button UseButton;      // 사용 버튼
    [SerializeField] private Button InfoButton;     // 정보 버튼
    [SerializeField] private Button DropButton;     // 버리기 버튼
    [SerializeField] private ItemInfoWindow InfoWindow; // infow창

    private UIInventorySlot CurrentSlot;
    private Canvas MainUICanvas;

    private void Start()
    {
        CanvasGroup.alpha = 0f;
        InitializeButtons();

        MainUICanvas = Shared.SharedUIManager.MainFrame;
        Debug.Log(MainUICanvas);
        Close();
    }

    private void InitializeButtons()
    {
        if (EquipButton != null) EquipButton.onClick.AddListener(OnEquipItem);
        if (UseButton != null) UseButton.onClick.AddListener(OnUseItem);
        if (InfoButton != null) InfoButton.onClick.AddListener(OnShowInfo);
        if (DropButton != null) DropButton.onClick.AddListener(OnDropItem);
    }

    public void Open(Vector2 _Position, UIInventorySlot _Slot)
    {
        CanvasGroup.alpha = 1f;
        CurrentSlot = _Slot;
        SetMenuItemsByItemType(CurrentSlot.CurrentItemIndex);
        gameObject.SetActive(true);
        SetPosition(_Position);
    }

    public void Close()
    {
        EquipButton.gameObject.SetActive(false);
        UseButton.gameObject.SetActive(false);
        InfoButton.gameObject.SetActive(false);
        DropButton.gameObject.SetActive(false);
        gameObject.SetActive(false);
        
        CurrentSlot = null;
    }


    private void SetMenuItemsByItemType(int _ItemIndex)
    {
        if (_ItemIndex == -1) 
            return;

        TableItemInfo.Info itemInfo = Shared.SharedTableManager.ItemInfo.Get(_ItemIndex);

        // 아이템 타입에 따라 버튼 활성화/비활성화
        if (EquipButton != null)
            EquipButton.gameObject.SetActive(itemInfo.ItemType == (int)eITEMTYPE.eITEMTYPE_WEAPON);
        if (UseButton != null)
            UseButton.gameObject.SetActive(itemInfo.ItemType == (int)eITEMTYPE.eITEMTYPE_CONSUMPTION);
        if (InfoButton != null)
            InfoButton.gameObject.SetActive(true);
        if (DropButton != null)
            DropButton.gameObject.SetActive(true);
    }
    

    private void SetPosition(Vector2 _Position)
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(MainUICanvas.GetComponent<RectTransform>(), _Position, MainUICanvas.worldCamera, out localPoint);
        //Screen Space - Camera 모드에서는 카메라 참조 필요 
        RectTransform.anchorMin = RectTransform.anchorMax = Vector2.zero;

        RectTransform.anchoredPosition = localPoint;
    }

    private void OnEquipItem()
    {
        if (CurrentSlot == null || CurrentSlot.CurrentItemIndex == -1)
            return;

        TableItemInfo.Info itemInfo = Shared.SharedTableManager.ItemInfo.Get(CurrentSlot.CurrentItemIndex);
        
        if (itemInfo.ItemType == (int)eITEMTYPE.eITEMTYPE_WEAPON) // 무기 타입 체크
        {
            WeaponManager weaponManager = Shared.SharedIngameManager.PlayerWeaponManager;
            weaponManager.SetWeaponType((eWEAPONTYPE)(itemInfo.Idx));
        }

        Close();
    }

    private void OnUseItem()
    {
        if (CurrentSlot == null || CurrentSlot.CurrentItemIndex == -1)
            return;

        ConsumptionItem consumptionItem = new ConsumptionItem();
        consumptionItem.SetItemInfo(CurrentSlot.CurrentItemIndex);
        consumptionItem.UseItem();

        CurrentSlot.UpdateSlotCount();
        Close();

    }

    private void OnShowInfo()
    {
        if (CurrentSlot != null && CurrentSlot.CurrentItemIndex != -1)
        {
            InfoWindow.ShowItemInfo(CurrentSlot.CurrentItemIndex);
        }
        Close();
    }

    private void OnDropItem()
    {
        if(CurrentSlot == null || CurrentSlot.CurrentItemIndex == -1)
            return;

        TableItemInfo.Info itemInfo = Shared.SharedTableManager.ItemInfo.Get(CurrentSlot.CurrentItemIndex);

        Transform playerTransform = Shared.SharedIngameManager.PlayerObj.transform; // 플레이어 위치와 방향
        Vector3 dropPosition = playerTransform.position + playerTransform.forward * 1f; // 플레이어 앞 1미터 지점
 //
        GameObject droppedItem = null; // 아이템 타입에 따라 다른 프리팹 가져오기
        switch ((eITEMTYPE)itemInfo.ItemType)
        {
            case eITEMTYPE.eITEMTYPE_WEAPON:
                droppedItem = Shared.SharedIngameManager.ItemManager.ItemFactory.CreateObj(itemInfo.Idx,itemInfo.ItemName);
                break;

            case eITEMTYPE.eITEMTYPE_CONSUMPTION:
                droppedItem = Shared.SharedIngameManager.ItemManager.ItemFactory.CreateObj(itemInfo.Idx, itemInfo.ItemName);
                break;

            case eITEMTYPE.eITEMTYPE_ETC:
                droppedItem = Shared.SharedIngameManager.ItemManager.ItemFactory.CreateObj(itemInfo.Idx, itemInfo.ItemName);
                break;
        }
        //
        Debug.Log(droppedItem);
        if (droppedItem != null)
        {

            droppedItem.transform.position = dropPosition;
            droppedItem.SetActive(true);

            droppedItem.transform.SetParent(Shared.SharedIngameManager.ItemManager.DroppedItemRoot);

            CurrentSlot.UpdateSlotCount();
        }

        Close();
    }
}
