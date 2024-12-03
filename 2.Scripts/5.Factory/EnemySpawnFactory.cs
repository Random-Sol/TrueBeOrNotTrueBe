using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;

public class EnemySpawnFactory : MonoBehaviour
{
    [Header("Sqawn Param")] // 스폰을 하기위한 값들
    // 위치(와 방향은 한몸), 몹의 종류, 소환에 필요한 시간, 최대 소환 개수, // 로밍포인트를 만들어둔다 일반적으로(움직임의 경로같은)
    [SerializeField] int MaximumSpawnCount = 10;
    [SerializeField] float DelaySpawnTime = 10f;
    [SerializeField] int LimitGenCount = 3;
    [SerializeField] int SimulataneousCount = 2; // 동시 생성 개수
    [SerializeField] eROAMMINGTYPE RoammingType;
    // 10 초마다 한마리씩 생성 생성되어있으면 생성되면 안됨 지워진 시점으로부터 10초있다가 생성 //참조하던것이 없어지면 변수에는 null이 남는다.

    GameObject SpawnPrefab;
    List<GameObject> SpawnEnemys;
    List<Vector3> WayPointList;
    List<GameObject> EnemyManager; // 바꿀려고시도중에나온
    MonsterFactroy monsterFactroy;

    string CharName;
    int SpawnObjIndex; 
    float CheckTime;
    bool IsEnable;

    private void Start()
    {
        monsterFactroy = new MonsterFactroy();
    }

    
    void Update()
    {
        if (Shared.IngameManager.CurrentState != eINGAMESTATE.eINGAMESTATE_PLAY)
        {
            return;
        }

        Spawnobj();

    }

    public void InitSet(int _Index)
    {
        

        SpawnObjIndex = _Index;
        SpawnEnemys = new List<GameObject>();
        WayPointList = new List<Vector3>();
        monsterFactroy.WayPointList = new List<Vector3>();
        //string charName = Shared.SharedGameTableManager.Get(TableName.CharacterInfoTable).ToS(_Index, CharacterInfoTable.Index.PrefabName.ToString());
        CharName = Shared.SharedTableManager.MonsterInfo.Get(_Index).PrefabName;
        SpawnPrefab = Shared.ResPoolManager.GetCharPrefab(CharName);
        CheckTime = 0;

        Transform root = transform.GetChild(0);
        for (int n = 0; n < root.childCount; n++)
        {
            WayPointList.Add(root.GetChild(n).position);
        }
        for (int n = 0; n < root.childCount; n++)
        {
            monsterFactroy.WayPointList.Add(root.GetChild(n).position);
        }
        IsEnable = true;

        //EnemyManager = new List<GameObject>();
        //SetObject(SpawnPrefab, 10, _Index);
    }
    
    void LateUpdate()
    {
        if (SpawnEnemys.Count > 0)
        {
            for (int n = 0; n < SpawnEnemys.Count; n++)
            {
                if (SpawnEnemys[n] == null)
                {
                    SpawnEnemys.RemoveAt(n);
                    break;
                }
            }
        }
    }

    public void Spawnobj()
    {
        if (MaximumSpawnCount > 0)
        {
            if (SpawnEnemys.Count < LimitGenCount)
            {
                CheckTime += Time.deltaTime;
                if (CheckTime >= DelaySpawnTime)
                {
                    CheckTime = 0;
                    for (int n = 0; n < SimulataneousCount; n++)
                    {
                        //int Startindex = StartingPoint();
                        //GameObject go = Instantiate(SpawnPrefab, WayPointList[Startindex], transform.rotation);
                        //Monster obj = go.GetComponent<Monster>();
                        GameObject go = monsterFactroy.CreateObj("");
                        Monster obj = monsterFactroy.MonsterObj;
                        SpawnEnemys.Add(go);
                        //GameObject go = GetObject(CharName);

                        obj.InitSetData(SpawnObjIndex, monsterFactroy.Startindex, WayPointList, RoammingType);
                        MaximumSpawnCount--;
                        if (SpawnEnemys.Count >= LimitGenCount)
                        {
                            break;
                        }
                    }

                }
            }
        }
    }
    public void SetObject(GameObject _Obj, int _Count, int _Index)
    {
        for (int i = 0; i < _Count; i++)
        {
            int Startindex = StartingPoint();
            GameObject obj = Instantiate(_Obj, WayPointList[Startindex], transform.rotation);
            obj.transform.name = Shared.SharedTableManager.MonsterInfo.Get(_Index).PrefabName;      // 이름을 정한다
            obj.SetActive(false);                                                                   // 객체를 비활성화
            EnemyManager.Add(obj);
            Debug.Log(obj);

            Monster Monsterobj = obj.GetComponent<Monster>();
            Monsterobj.InitSetData(SpawnObjIndex, Startindex, WayPointList, RoammingType);          // 리스트에 저장
        }
    }

    public GameObject GetObject(string _Name)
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
                    SetObject(Obj, 1, SpawnObjIndex); // 총알을 새롭게 생성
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

    public void DestroySpawnObj()
    {
        IsEnable = false;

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

}
// 중복if문에서는 우선순위 확인
// 게임만들때 가시적으로 도구 추천해주심 Gizoms
