using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyWeapon
{

    private IWeapon Weapon; // 접근점

    public void SetWeapon(IWeapon _Weapon)  // 무기 교환
    {
        this.Weapon = _Weapon;
    }

    public void Attack()
    {
        Weapon.WeaponAttack();
    }
}
