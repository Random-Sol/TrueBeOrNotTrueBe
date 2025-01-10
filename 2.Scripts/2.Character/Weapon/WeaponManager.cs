using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

public enum eWEAPONTYPE
{
    eWEAPONTYPE_SWORD   =1,
    eWEAPONTYPE_HANDGUN,
}

public class WeaponManager
{

    private IWeapon[] Weapons;
    public IWeapon Weapon;     // 접근점
    public eWEAPONTYPE NowWeaPonType;
    public int Att;
    Transform WeaponTransform;
    GameObject WeaponObj;
    WeaponFactory WeaponFactoryObj;

    public WeaponManager()
    {
        Weapons = new IWeapon[]
        {
            new Sword(),
            new HandGun(),
        };
        WeaponFactoryObj = new WeaponFactory();
        //if (Shared.SharedIngameManager.PlayerObj != null)
        //    WeaponTransform = Shared.SharedIngameManager.PlayerObj.transform.Find("weapon_r");
    }

    public void Initialize(Transform playerWeaponTransform)
    {
        WeaponTransform = playerWeaponTransform;
        WeaponFactoryObj.Initialize(WeaponTransform);
    }

    public void SetInitWeapon()
    {
        for (int i = 0; i < Weapons.Length; i++)
        {
            int index = i + 1;
            GameObject obj = Shared.SharedResPoolManager.GetWeaponPreFab(Shared.SharedTableManager.WeaponItemInfo.Get(index).PrefabName);
            WeaponFactoryObj.SetObject(obj , index);
        }
    }

    public void SetWeaponType(eWEAPONTYPE _WeaponType)
    {
        Debug.Log(WeaponTransform);
        if (WeaponTransform != null)
        {
            foreach (Transform child in WeaponTransform)
            {
                child.gameObject.SetActive(false);
            }
        }
        int index = (int)_WeaponType;

        NowWeaPonType = _WeaponType;
        Weapon = Weapons[(int)_WeaponType - 1];  // -1은 웨폰인덱스 0부터
        
        WeaponFactoryObj.CreateObj(index, Shared.SharedTableManager.WeaponItemInfo.Get(index).PrefabName); // 무기 생성 및 공격력 설정
        Att = Shared.SharedTableManager.WeaponItemInfo.Get(index).Att;
    }



    public void WeaponAttack()
    {
        Weapon.WeaponAttack();
    }



    public void ChangeWeapon()
    {
       
    }
}
