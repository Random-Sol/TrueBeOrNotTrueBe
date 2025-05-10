using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class WeaponItem : ItemInfoBase
{
    WeaponManager WeaponManager;
    int WeaponDamege;
   
    public void Equip(int _Index)
    {
        eWEAPONTYPE type = (eWEAPONTYPE)_Index - 1;
        WeaponManager.SetWeaponType(type);
    }

    public override void SetItemInfo(int _Idx)
    {
        WeaponManager = Shared.SharedIngameManager.PlayerWeaponManager;
        base.SetItemInfo(_Idx);
        WeaponDamege = WeaponManager.Att;
    }
    
}
