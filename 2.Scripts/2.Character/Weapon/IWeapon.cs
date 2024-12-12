using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IWeapon  //Strategy
{
    void WeaponAttack(); 
    void GetDamage(int _Damage);
}
// 전략패턴 넣어오기 조이스틱
// 포톤 공부 