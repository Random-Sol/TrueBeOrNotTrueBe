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
    public int Att;
    WeaponFactory weaponFactoryObj;
    public WeaponManager()
    {
        Weapons = new IWeapon[]
        {
            new HandGun(),
            new Sword(),
        };
        Weapon = Weapons[(int)eWEAPONTYPE.eWEAPONTYPE_HANDGUN]; // 무기의
        weaponFactoryObj = new WeaponFactory();
    }

    public void SetWeaponType(eWEAPONTYPE _WeaponType)
    {

        //Component component = gameObject.GetComponent<IWeapon>() as Component;  // 현재 게임 오브젝트의 IWeapon 타입의 컴포넌트를 가져온다.

        //if (component != null)
        //{
        //    Destroy(component);
        //}
        int index = (int)_WeaponType + 1; // +1은 프리펩의 인덱스는 1부터시작하기때문
        switch (_WeaponType)
        {
            case eWEAPONTYPE.eWEAPONTYPE_HANDGUN:
                NowWeaPonType = eWEAPONTYPE.eWEAPONTYPE_HANDGUN;
                Weapon = Weapons[(int)eWEAPONTYPE.eWEAPONTYPE_HANDGUN];
                break;
            case eWEAPONTYPE.eWEAPONTYPE_SWORD:
                NowWeaPonType = eWEAPONTYPE.eWEAPONTYPE_SWORD;
                Weapon = Weapons[(int)eWEAPONTYPE.eWEAPONTYPE_SWORD];
                break;
        }
        weaponFactoryObj.CreateObj(index, Shared.SharedTableManager.WeaponPrefab.Get(index).PrefabName);
        Att = Shared.SharedTableManager.WeaponPrefab.Get(index).Att;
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
