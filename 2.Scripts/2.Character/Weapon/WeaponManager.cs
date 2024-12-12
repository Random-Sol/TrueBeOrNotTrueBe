using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

public enum eWEAPONTYPE
{
    eWEAPONTYPE_HANDGUN,
    eWEAPONTYPE_SWARD,
    eWEAPONTYPE_RIFLE
}

public class WeaponManager
{

    public IWeapon[] Weapons;
    private IWeapon Weapon;     // 접근점

    public WeaponManager()
    {
        Weapons = new IWeapon[]
        {
            new HandGun(),
            new Sword(),
        };
        Weapon = Weapons[0];
    }

    //private void SetWeaponType(eWEAPONTYPE _WeaponType)
    //{

    //    Component component = gameObject.GetComponent<IWeapon>() as Component;  // 현재 게임 오브젝트의 IWeapon 타입의 컴포넌트를 가져온다.

    //    if (component != null)
    //    {
    //        Destroy(component);
    //    }

    //    switch (_WeaponType)
    //    {
    //        case eWEAPONTYPE.eWEAPONTYPE_HANDGUN:
    //            Weapon = gameObject.GetComponent<HandGun>();
    //            MyWeapon = HandGunObj;
    //            break;
    //        case eWEAPONTYPE.eWEAPONTYPE_SWARD:
    //            Weapon = gameObject.GetComponent<Sward>();
    //            MyWeapon = SwardObj;
    //            break;
    //    }
    //}

    //void Start()
    //{
    //    SetWeaponType(eWEAPONTYPE.eWEAPONTYPE_HANDGUN);
    //}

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
