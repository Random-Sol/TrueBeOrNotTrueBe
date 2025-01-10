using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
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
    public int EnemyCount;
    public Transform FactoryParent { get; set; }
    public override GameObject CreateObj(int _CharIndex, string _Name, int _Count = 1) // 필요한거 인덱스 이름 생성갯수 // 이름 액티브로 바꿀듯
    {
        eMONSTERTYPE type = (eMONSTERTYPE)_CharIndex;
        MonsterGameObj = SpawnEnemyObj(_Name, _CharIndex);
        //GameObject monsterObj = Shared.SharedResPoolManager.GetCharPrefab(Shared.SharedTableManager.MonsterInfo.Get(_CharIndex).PrefabName);
        //Startindex = StartingPoint();
        //MonsterGameObj = Object.Instantiate(monsterObj, WayPointList[Startindex], Quaternion.identity);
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
        MonsterObj.MonsterType = type;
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
    public GameObject SpawnEnemyObj(string monsterName, int _Index)
    {
        GameObject enemy = GetObject(monsterName, _Index);
        if (enemy != null)
        {
            enemy.SetActive(true);
            EnemyCount = EnemyCount + 1;
            // 필요한 경우 몬스터의 위치, 상태 등을 초기화
        }
        return enemy;
    }

    public override void SetObject(GameObject _Obj, int _Index, int _Count = 1, Transform _Parent = null)
    {
        for (int i = 0; i < _Count; i++)
        {
            int Startindex = StartingPoint();
            GameObject obj = Object.Instantiate(_Obj, WayPointList[Startindex], Quaternion.identity);
            obj.transform.SetParent(_Parent ? _Parent : FactoryParent); // 부모 설정
            obj.transform.name = Shared.SharedTableManager.MonsterInfo.Get(_Index).PrefabName;      // 이름을 정한다
            obj.SetActive(false);                                                                   // 객체를 비활성화
            EnemyManager.Add(obj);  // 리스트에 저장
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

            if (!Obj.activeSelf) // 비활성화된 오브젝트를 찾았다면
            {
                MonsterObj = Obj.GetComponent<Monster>();
                MonsterObj.InitSetData(_Index, StartingPoint(), WayPointList, RoammingType);
                return EnemyManager[i];
            }

            // 마지막 오브젝트까지 확인했고 모두 사용 중이라면
            if (i == Count - 1)
            {
                SetObject(Obj, _Index);
                return EnemyManager[Count]; // 새로 추가된 오브젝트 반환
            }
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
