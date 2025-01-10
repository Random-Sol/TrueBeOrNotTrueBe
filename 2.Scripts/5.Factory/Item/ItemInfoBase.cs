using System;
using System.Collections;
using System.Collections.Generic;
using DefineEnums;
using UnityEngine;
using UnityEngine.UIElements;

public abstract class ItemInfoBase
{
    public TableItemInfo.Info ItemData { get; protected set; }
    public string ItemName { get; protected set; }
    public string Description { get; protected set; }
    public string IconName { get; protected set; }
    public int ItemCount { get; protected set; }
    public int MaxStack { get; protected set; }
    public eITEMTYPE ItemType { get; protected set; }
    public bool IsStackable { get; protected set; }


    public virtual void SetItemInfo(int _Idx)
    {
        ItemData = Shared.SharedTableManager.ItemInfo.Get(_Idx);
        ItemName = ItemData.ItemName;
        Description = ItemData.Description;
        IconName = ItemData.IconName;
        ItemType = (eITEMTYPE)ItemData.ItemType;
        MaxStack = ItemData.MaxStack;
        IsStackable = ItemData.IsStackable;
    }

    public virtual void ShowInfo()
    {
        // 기본 아이템 정보 표시 로직
        Debug.Log($"아이템 이름: {ItemName}\n설명: {Description}");
    }

    public virtual void Drop()
    {
        // 아이템 버리기 기본 로직
        Debug.Log($"{ItemName} 아이템을 버렸습니다.");
    }
}
