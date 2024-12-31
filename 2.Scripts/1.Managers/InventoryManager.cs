using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    Transform SlotParent; // 슬롯들이 생성될 부모 Transform
    List<UIInventorySlot> Slots = new List<UIInventorySlot>();
    const int Slot_Count = 24;

    private void Start()
    {
        SlotParent = GetComponentInChildren<GridLayoutGroup>().transform;
        if (SlotParent != null)
        {
            CreateInventorySlots();
        }
        else
        {
            Debug.LogError("Slot Parent not found!");
        }
    }

    public bool AddItem(int itemIndex, int amount = 1)
    {
        var itemData = Shared.SharedTableManager.ItemInfo.Get(itemIndex);

        if (itemData.IsStackable == true) // 스택 가능한 아이템인 경우 기존 슬롯에 추가
        {
            foreach (var slot in Slots)
            {
                if (slot.CurrentItemIndex == itemIndex && slot.ItemAmount < itemData.MaxStack)
                {
                    slot.SetItem(itemIndex, slot.ItemAmount + amount);
                    return true;
                }
            }
        }

        foreach (var slot in Slots) // 새 슬롯에 아이템 추가
        {
            if (slot.CurrentItemIndex == -1)
            {
                slot.SetItem(itemIndex, amount);
                return true;
            }
        }

        return false;
    }

    public void FilterItems(int filterType)
    {
        foreach (var slot in Slots)
        {
            if (slot.CurrentItemIndex != -1)
            {
                var itemData = Shared.SharedTableManager.ItemInfo.Get(slot.CurrentItemIndex);
                bool shouldShow = filterType == 0 || itemData.ItemType == filterType;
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
                slot.AmountText.text = "Empty";
                slot.IconImage.sprite = null;
            }
        }
    }
}

