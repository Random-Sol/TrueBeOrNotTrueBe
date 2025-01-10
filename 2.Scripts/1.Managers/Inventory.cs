using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour // 인벤토리로
{
    [SerializeField] InventoryContextMenu ContextMenu;
    Transform SlotParent; // 슬롯들이 생성될 부모 Transform
    Dictionary<int, ItemInfoBase> InventoryData = new Dictionary<int, ItemInfoBase>();
    List<UIInventorySlot> Slots = new List<UIInventorySlot>();
    int Slot_Count = 24;

    private UIInventorySlot DragSlot;
    // // private Dictionary<int, TableItemInfo.Info> ItemDataDictionary = new Dictionary<int, TableItemInfo.Info>();
    private void Awake()
    {
        if (Shared.Inventory == null)
            Shared.Inventory = this;
        SlotParent = GetComponentInChildren<GridLayoutGroup>().transform;
        if (SlotParent != null)
        {
            CreateInventorySlots();
        }
        else
        {
            Debug.LogError("Slot Parent not found");
        }
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void Open()
    {
        gameObject.SetActive(true);

    }
    public bool AddItem(int _ItemIndex, int _Amount = 1)
    {
        TableItemInfo.Info itemData = Shared.SharedTableManager.ItemInfo.Get(_ItemIndex);

        if (itemData.IsStackable == true) // 스택 가능한 아이템인 경우 기존 슬롯에 추가
        {
            foreach (UIInventorySlot _Slot in Slots)
            {
                if (_Slot.CurrentItemIndex == _ItemIndex && _Slot.ItemAmount < itemData.MaxStack)
                {
                    _Slot.SetItem(_ItemIndex, _Slot.ItemAmount + _Amount);
                    return true;
                }
            }
        }

        foreach (UIInventorySlot _Slot in Slots) // 새 슬롯에 아이템 추가
        {
            if (_Slot.CurrentItemIndex == -1)
            {
                _Slot.SetItem(_ItemIndex, _Amount);

                return true;
            }
        }

        return false;
    }
    public void FilterItems(int _FilterType)
    {
        foreach (UIInventorySlot slot in Slots)
        {
            if (slot.CurrentItemIndex != -1)
            {
                TableItemInfo.Info itemData = Shared.SharedTableManager.ItemInfo.Get(slot.CurrentItemIndex);
                bool shouldShow = _FilterType == 0 || itemData.ItemType == _FilterType;
                slot.gameObject.SetActive(shouldShow);
            }
        }
    }
    private void CreateInventorySlots()
    {
        for (int i = 0; i < Slot_Count; i++)
        {
            GameObject slotObj = Instantiate(Shared.ResPoolManager.GetUIPreFab("UIITEMSLOT"));
            if (slotObj != null)
            {
                slotObj.transform.SetParent(SlotParent); // 해당 Object의 부모를 매개변수로 받은 transform으로 설정
                slotObj.transform.localScale = Vector3.one;
                slotObj.transform.localPosition = Vector3.zero;
                UIInventorySlot slot = slotObj.GetComponent<UIInventorySlot>();
                if (slot != null)
                {
                    Slots.Add(slot);
                }
                slot.Clear(); // 초기화
            }
        }
        GameObject dragSlotObj = Instantiate(Shared.ResPoolManager.GetUIPreFab("UIITEMSLOT")); // DragSlot
        if (dragSlotObj != null)
        {
            dragSlotObj.transform.SetParent(SlotParent);
            dragSlotObj.transform.localScale = Vector3.one;
            dragSlotObj.transform.localPosition = Vector3.zero;
            UIInventorySlot dragSlot = dragSlotObj.GetComponent<UIInventorySlot>();

            if (dragSlot != null)
            {
                dragSlot.Clear();
                dragSlot.gameObject.SetActive(false); // 처음에는 비활성화
                SetDragSlot(dragSlot);
            }
        }
    }

    public void SetDragSlot(UIInventorySlot _Slot)
    {
        DragSlot = _Slot;
    }
    public UIInventorySlot GetDragSlot()
    {
        return DragSlot;
    }
    public void ClearDragSlot()
    {
        if (DragSlot != null)
        {
            DragSlot.Clear();
            DragSlot.gameObject.SetActive(false);
            DragSlot = null;
        }
    }

    public void ShowContextMenu(Vector2 _Position, UIInventorySlot _Slot)
    {
        if (ContextMenu != null)
        {
            ContextMenu.Open(_Position, _Slot);
        }

    }
    public void CloseContextMenu()
    {
        if (ContextMenu != null)
        {
            ContextMenu.Close();
        }
    }


    public void UpdateSlotData(int _SlotIndex, int _ItemIndex, int _Amount)
    {
        if (_SlotIndex < 0 || _SlotIndex >= Slots.Count) // 슬롯 범위 체크 
        {
            Debug.LogError("Invalid slot index : " + _SlotIndex);
            return;
        }

        UIInventorySlot slot = Slots[_SlotIndex];  // 슬롯 데이터 업데이트

        if (_ItemIndex == -1)
        {
            slot.Clear();
            if (InventoryData.ContainsKey(_SlotIndex))
            {
                InventoryData.Remove(_SlotIndex);
            }
        }
        else // 아이템 정보 업데이트
        {
            TableItemInfo.Info itemInfo = Shared.SharedTableManager.ItemInfo.Get(_ItemIndex);
            if (itemInfo != null)
            {
                slot.SetItem(_ItemIndex, _Amount);
                // 아이템 타입에 따라 적절한 ItemInfoBase 객체 생성
                ItemInfoBase itemData;
                if (itemInfo.ItemType == (int)eITEMTYPE.eITEMTYPE_WEAPON)
                {
                    itemData = new WeaponItem();
                }
                else if (itemInfo.ItemType == (int)eITEMTYPE.eITEMTYPE_CONSUMPTION) 
                {
                    itemData = new ConsumptionItem(); // 적절한 아이템 클래스로 대체
                }
                else
                    itemData = new ETCItem();

                if (itemData != null)
                {
                    itemData.SetItemInfo(_ItemIndex);
                    InventoryData[_SlotIndex] = itemData;
                }
            }
        }
        SaveInventoryData(); // 인벤토리 데이터 저장
    }

    private void SaveInventoryData()
    {
        foreach(var keyAndValue in InventoryData)
        {
            int slotIndex = keyAndValue.Key;
            ItemInfoBase itemData = keyAndValue.Value;
            // 여기에 실제 저장 로직 구현
            // 예: 파일로 저장, PlayerPrefs 사용, 서버 전송 등
        }
    }
}

