using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConsumptionItem : ItemInfoBase
{
    private int RestoreHP;
    private int IncreaseMaxHP;   
    private int IncreaseAtt;
    private int IncreaseDef;
    private int StartIndex = 100;

    public override void SetItemInfo(int _Idx)
    {
        base.SetItemInfo(_Idx);
        int itemIndex = _Idx - StartIndex; 
        TableConsumptionItemInfo.Info ConsumptionItemInfo = Shared.SharedTableManager.ConsumptionItemInfo.Get(itemIndex);
        RestoreHP = ConsumptionItemInfo.HP;
        IncreaseMaxHP = ConsumptionItemInfo.MAXHP;
        IncreaseAtt = ConsumptionItemInfo.ATT;
        IncreaseDef = ConsumptionItemInfo.DEF;
    }

    public void UseItem()
    {
        if (ItemType != eITEMTYPE.eITEMTYPE_CONSUMPTION)
            return;

        Shared.SharedIngameManager.PlayerObj.ApplyConsumptionEffect(RestoreHP, IncreaseMaxHP, IncreaseAtt, IncreaseDef);

        ItemCount--;
    }
}
