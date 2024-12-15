using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterFactroy : ObjFatory
{
    public Monster MonsterObj;
    public AIMonster AIMonsterObj;
    public AIZombie AIZombieObj;
    public AIMutant AIMutantObj;
    public GameObject MonsterGameObj;
    public List<Vector3> WayPointList;
    public eROAMMINGTYPE RoammingType;
    public int Startindex;
    public List<GameObject> EnemyManager;

    public override GameObject CreateObj(int _CharIndex, string _Name, int _Count = 1) // 필요한거 인덱스 이름 생성갯수
    {
        eMONSTERTYPE type = (eMONSTERTYPE)_CharIndex;
        GameObject monsterObj = Shared.SharedResPoolManager.GetCharPrefab(Shared.SharedTableManager.MonsterInfo.Get(_CharIndex).PrefabName);
        Startindex = StartingPoint();
        MonsterGameObj = Object.Instantiate(monsterObj, WayPointList[Startindex], Quaternion.identity);
        switch (type)
        {
            case eMONSTERTYPE.eMONSTERTYPE_ZOMBIE1:
                MonsterObj = MonsterGameObj.GetComponent<Monster>();
                AIMonsterObj = MonsterGameObj.GetComponent<AIZombie>();
                break;
            case eMONSTERTYPE.eMONSTERTYPE_MUTANT:
                MonsterObj = MonsterGameObj.GetComponent<Monster>();
                AIMonsterObj = MonsterGameObj.GetComponent<AIMutant>();
                break;
        }

        return MonsterGameObj;
    }

    int StartingPoint()
    {
        int index = 0;
        switch (RoammingType)
        {
            case eROAMMINGTYPE.eROAMMINGTYPE_RANDOMINDEX:
                index = Random.Range(0, WayPointList.Count);
                break;
            default:
                index = 0;
                break;
        }
        return index;
    }

    public override void SetObject(GameObject _Obj, int _Index, int _Count = 1)
    {

        for (int i = 0; i < _Count; i++)
        {
            int Startindex = StartingPoint();
            GameObject obj = Object.Instantiate(_Obj, WayPointList[Startindex], Quaternion.identity);
            obj.transform.name = Shared.SharedTableManager.MonsterInfo.Get(_Index).PrefabName;      // 이름을 정한다
            obj.SetActive(false);                                                                   // 객체를 비활성화
            EnemyManager.Add(obj);
            Debug.Log(obj);

            MonsterObj = obj.GetComponent<Monster>();
            MonsterObj.InitSetData(_Index, Startindex, WayPointList, RoammingType);          // 리스트에 저장
        }
    }

    public override GameObject GetObject(string _Name, int _Index)
    {
        if (EnemyManager == null)
        {
            return null;
        }
        int Count = EnemyManager.Count;
        for (int i = 0; i < Count; i++)
        {
            if (_Name != EnemyManager[i].name) // 이름이 같지 않으면
            {
                continue;
            }
            GameObject Obj = EnemyManager[i];

            if (Obj.activeSelf == true) // 활성화가 되어있다면
            {
                if (i == Count - 1) // 리스트의 마지막까지 돌았지만 모든 객체가 사용중이라면
                {
                    SetObject(Obj, _Index); // 몬스터을 새롭게 생성
                    return EnemyManager[i + 1];
                }
                continue;
            }
            return EnemyManager[i];
        }
        return null;
    }

    public void MemoryDelete() // 메모리 삭제.
    {
        if (EnemyManager == null)
            return;

        int Count = EnemyManager.Count;

        for (int i = 0; i < Count; i++)
        {
            GameObject obj = EnemyManager[i];
            GameObject.Destroy(obj);
        }
        EnemyManager = null;
    }

}
