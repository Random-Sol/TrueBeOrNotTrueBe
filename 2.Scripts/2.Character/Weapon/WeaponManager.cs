using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

public enum eWEAPONTYPE
{
    eWEAPONTYPE_HANDGUN,
    eWEAPONTYPE_SWORD,
}

public class WeaponManager
{

    private IWeapon[] Weapons;
    public IWeapon Weapon;     // 접근점
    public eWEAPONTYPE NowWeaPonType;

    private BoxCollider meleeArea;

    public WeaponManager()
    {
        Weapons = new IWeapon[]
        {
            new HandGun(),
            new Sword(),
        };
        Weapon = Weapons[(int)eWEAPONTYPE.eWEAPONTYPE_HANDGUN]; // 무기의
    }

    public void SetWeaponType(eWEAPONTYPE _WeaponType)
    {

        //Component component = gameObject.GetComponent<IWeapon>() as Component;  // 현재 게임 오브젝트의 IWeapon 타입의 컴포넌트를 가져온다.

        //if (component != null)
        //{
        //    Destroy(component);
        //}


        GameObject WeaponObj = null;

        switch (_WeaponType)
        {
            case eWEAPONTYPE.eWEAPONTYPE_HANDGUN:
                NowWeaPonType = eWEAPONTYPE.eWEAPONTYPE_HANDGUN;
                Weapon = Weapons[(int)eWEAPONTYPE.eWEAPONTYPE_HANDGUN];
                WeaponObj = Shared.SharedResPoolManager.GetWeaponPreFab(Shared.SharedTableManager.WeaponPrefab.Get((int)eWEAPONTYPE.eWEAPONTYPE_HANDGUN + 1).PrefabName);
                
                break;
            case eWEAPONTYPE.eWEAPONTYPE_SWORD:
                NowWeaPonType = eWEAPONTYPE.eWEAPONTYPE_SWORD;
                Weapon = Weapons[(int)eWEAPONTYPE.eWEAPONTYPE_SWORD];
                WeaponObj = Shared.SharedResPoolManager.GetWeaponPreFab(Shared.SharedTableManager.WeaponPrefab.Get((int)eWEAPONTYPE.eWEAPONTYPE_SWORD + 1).PrefabName);
                meleeArea = WeaponObj.GetComponent<BoxCollider>();
                break;
        }

        GameObject go = GameObject.Find("hand_r");
        go = Object.Instantiate(WeaponObj, go.transform);

    }

    //public void ChangeHandGun()
    //{
    //    SetWeaponType(eWEAPONTYPE.eWEAPONTYPE_HANDGUN);
    //}

    //public void ChangeSward()
    //{
    //    SetWeaponType(eWEAPONTYPE.eWEAPONTYPE_SWARD);
    //}


    public void WeaponAttack()
    {

        Weapon.WeaponAttack();
    }



    public void ChangeWeapon()
    {
       
    }
}
