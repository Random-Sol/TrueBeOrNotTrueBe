using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponFactory : ObjFatory
{
    public eWEAPONTYPE WeaPonType;
    public List<GameObject> WeaponList;

    public override GameObject CreateObj(int _CharIndex, string _Name, int _Count = 1)
    {
        GameObject WeaponObj = null;
        WeaPonType = (eWEAPONTYPE)_CharIndex - 1;// -1은 웨폰타입은 0부터시작하기때문
        switch (WeaPonType)
        {
            case eWEAPONTYPE.eWEAPONTYPE_HANDGUN:
                WeaponObj = Shared.SharedResPoolManager.GetWeaponPreFab(Shared.SharedTableManager.WeaponPrefab.Get(_CharIndex).PrefabName);
                break;
            case eWEAPONTYPE.eWEAPONTYPE_SWORD:
                WeaponObj = Shared.SharedResPoolManager.GetWeaponPreFab(Shared.SharedTableManager.WeaponPrefab.Get(_CharIndex).PrefabName);
                DamageDetectZone zone = WeaponObj.GetComponentInChildren<DamageDetectZone>();
                BoxCollider boxCollider = WeaponObj.GetComponent<BoxCollider>(); ;
                zone.IniteSet(Shared.SharedIngameManager.PlayerObj, boxCollider);
                break;
        }
        GameObject go = GameObject.Find("hand_r");
        go = Object.Instantiate(WeaponObj, go.transform);
        return go;
    }


    public override void SetObject(GameObject _Obj, int _Index, int _Count = 1)
    {
        GameObject go = GameObject.Find("hand_r");
        for (int i = 0; i < _Count; i++)
        {
            
            GameObject obj = Object.Instantiate(_Obj, go.transform);
            obj.transform.name = Shared.SharedTableManager.WeaponPrefab.Get(_Index).PrefabName;      // 이름을 정한다
            obj.SetActive(false);                                                                   // 객체를 비활성화
            WeaponList.Add(obj);
            Debug.Log(obj);

            //MonsterObj = obj.GetComponent<Monster>();
            //MonsterObj.InitSetData(_Index, Startindex, WayPointList, RoammingType);          // 리스트에 저장
        }
    }

    public override GameObject GetObject(string _Name, int _Index)
    {
        if (WeaponList == null)
        {
            return null;
        }
        int Count = WeaponList.Count;
        for (int i = 0; i < Count; i++)
        {
            if (_Name != WeaponList[i].name) // 이름이 같지 않으면
            {
                continue;
            }
            GameObject Obj = WeaponList[i];

            if (Obj.activeSelf == true) // 활성화가 되어있다면
            {
                if (i == Count - 1) // 리스트의 마지막까지 돌았지만 모든 객체가 사용중이라면
                {
                    SetObject(Obj, _Index); // 몬스터을 새롭게 생성
                    return WeaponList[i + 1];
                }
                continue;
            }
            return WeaponList[i];
        }
        return null;
    }
}