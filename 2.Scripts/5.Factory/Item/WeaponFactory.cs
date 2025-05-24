using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponFactory : ObjFatory
{
    public eWEAPONTYPE WeaPonType;
    public List<GameObject> WeaponList;
    public List<GameObject> GrenadeList;
    public List<GameObject> AvartarWeaponList;

    private Transform PlayerWeaponTransform;
    private Transform AvartarWeaponTransform;
    public void Initialize(Transform _PlayerWeaponTransform)
    {
        PlayerWeaponTransform = _PlayerWeaponTransform;
    }
    public override GameObject CreateObj(int _CharIndex, string _Name, int _Count = 1)
    {
        GameObject WeaponObj = SpawnWeaponObj(_Name, _CharIndex);
        if (WeaponObj != null)
            {
            WeaPonType = (eWEAPONTYPE)_CharIndex;
            switch (WeaPonType)
            {
                case eWEAPONTYPE.eWEAPONTYPE_SWORD:
                    DamageDetectZone zone = WeaponObj.GetComponentInChildren<DamageDetectZone>();
                    BoxCollider boxCollider = zone.GetComponent<BoxCollider>(); ;
                    zone.IniteSet(Shared.SharedIngameManager.PlayerObj, boxCollider);

                    break;
                case eWEAPONTYPE.eWEAPONTYPE_HANDGUN:
                    SetGrenade();
                    break;
            }
        }
        return WeaponObj;
    }

    public GameObject SpawnWeaponObj(string _WeaponName, int _Index)
    {
        GameObject weapon = GetObject(_WeaponName, _Index);
        if (weapon != null)
        {
            weapon.SetActive(true);
            
            // 필요한 경우 몬스터의 위치, 상태 등을 초기화
        }
        return weapon;
    }

    public override void SetObject(GameObject _Obj, int _Index, int _Count = 1, Transform _Parent = null) // 다른위치에 생성하고싶을때 _Parent사용
    {
        if (WeaponList == null)
        {
            WeaponList = new List<GameObject>();
        }

        for (int i = 0; i < _Count; i++)
        {
            GameObject obj;
            if (_Parent != null)
                obj = Object.Instantiate(_Obj, _Parent);
            else
                obj = Object.Instantiate(_Obj, PlayerWeaponTransform);
            obj.transform.name = Shared.SharedTableManager.WeaponItemInfo.Get(_Index).PrefabName;      // 이름을 정한다
            obj.SetActive(false);                                                                   // 객체를 비활성화
            WeaponList.Add(obj);
            WeaponItem itemObj = new WeaponItem();
            if (itemObj != null)
            {
                itemObj.SetItemInfo(_Index);
            }
            else
            {
                Debug.Log("아이템으로 등록되지 않은 아이템");
            }
            obj = null;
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

            if (!Obj.activeSelf) // 비활성화된 오브젝트를 찾았다면
            {
                return WeaponList[i]; // 바로 반환
            }
    
            if (i == Count - 1) // 마지막 오브젝트까지 확인했고 모두 사용 중이라면
            {
                SetObject(Obj, _Index); // 새로운 오브젝트 생성
                return WeaponList[Count]; // 새로 추가된 오브젝트 반환
            }
        }
        return null;
    }

    public void SetGrenade()
    {
        if (GrenadeList == null)
        {
            GrenadeList = new List<GameObject>();
        }

        GameObject Grenadeobj = Resources.Load("Items/WeaPons/" + "Grenade") as GameObject;
        GameObject obj = Object.Instantiate(Grenadeobj, Shared.SharedIngameManager.AIPlayerObj.WeaponHolder_l);
        obj.transform.name = Grenadeobj.name;      // 이름을 정한다
        obj.SetActive(false);                                                                   // 객체를 비활성화
        GrenadeList.Add(obj);
    }

    public GameObject GetGrenade()
    {
        if (GrenadeList == null)
        {
            return null;
        }
        int Count = GrenadeList.Count;
        for (int i = 0; i < Count; i++)
        {
            GameObject Obj = GrenadeList[i];

            if (!Obj.activeSelf) // 비활성화된 오브젝트를 찾았다면
            {
                return GrenadeList[i]; // 바로 반환
            }

            if (i == Count - 1) // 마지막 오브젝트까지 확인했고 모두 사용 중이라면
            {
                SetGrenade(); // 새로운 오브젝트 생성
                return GrenadeList[Count]; // 새로 추가된 오브젝트 반환
            }
        }
        return null;
    }

    public void SetWeaponForAvartar(Transform _AavartarWeaponTransform)
    {
        if (AvartarWeaponList == null)
        {
            AvartarWeaponList = new List<GameObject>();
        }
        AvartarWeaponTransform = _AavartarWeaponTransform;
        //GameObject obj = Object.Instantiate(_Obj, AvartarWeaponTransform)

    }
}