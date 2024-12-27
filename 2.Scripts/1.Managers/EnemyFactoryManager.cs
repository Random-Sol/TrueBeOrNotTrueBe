using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;

public class EnemyFactoryManager : MonoBehaviour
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
    
    MonsterFactroy MonsterFactroyObj;

    string CharName;
    int SpawnObjIndex; 
    float CheckTime;
    bool IsEnable;

    private void Start()
    {
        MonsterFactroyObj = new MonsterFactroy();
        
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
        MonsterFactroyObj.EnemyManager = new List<GameObject> ();
        SpawnEnemys = new List<GameObject>();
        MonsterFactroyObj.WayPointList = new List<Vector3>();
        //string charName = Shared.SharedGameTableManager.Get(TableName.CharacterInfoTable).ToS(_Index, CharacterInfoTable.Index.PrefabName.ToString());
        CharName = Shared.SharedTableManager.MonsterInfo.Get(_Index).PrefabName;
        SpawnPrefab = Shared.ResPoolManager.GetCharPrefab(CharName);
        CheckTime = 0;

        Transform root = transform.GetChild(0);
        for (int n = 0; n < root.childCount; n++)
        {
            MonsterFactroyObj.WayPointList.Add(root.GetChild(n).position);
        }
        IsEnable = true;
        InitializeMonsterPool(Shared.SharedTableManager.MonsterInfo.Get((int)eMONSTERTYPE.eMONSTERTYPE_ZOMBIE1).Index, 10);
        InitializeMonsterPool(Shared.SharedTableManager.MonsterInfo.Get((int)eMONSTERTYPE.eMONSTERTYPE_MUTANT).Index, 1);
        //EnemyManager = new List<GameObject>();
        //SetObject(SpawnPrefab, 10, _Index);
    }
    
    void LateUpdate()
    {
        if (Shared.IngameManager.CurrentState != eINGAMESTATE.eINGAMESTATE_PLAY)
        {
            return;
        }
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
        {
            //if (MaximumSpawnCount > 0)
            //{
            //    if (SpawnEnemys.Count < LimitGenCount)
            //    {
            //        CheckTime += Time.deltaTime;
            //        if (CheckTime >= DelaySpawnTime)
            //        {
            //            CheckTime = 0;
            //            for (int n = 0; n < SimulataneousCount; n++)
            //            {
            //                GameObject monsterObj = MonsterFactroyObj.CreateObj(2, "");
            //                Monster obj = monsterObj.GetComponent<Monster>();
            //                SpawnEnemys.Add(monsterObj);
            //                if (obj != null)
            //                {
            //                    obj.InitSetData(SpawnObjIndex, MonsterFactroyObj.Startindex, MonsterFactroyObj.WayPointList, RoammingType);
            //                }
            //                //GameObject go = GetObject(CharName);


            //                MaximumSpawnCount--;
            //                if (SpawnEnemys.Count >= LimitGenCount)
            //                {
            //                    break;
            //                }
            //            }

            //        }
            //    }
            //}
        }
        if (MaximumSpawnCount > 0 && SpawnEnemys.Count < LimitGenCount)
        {
            Debug.Log(SpawnEnemys.Count);
            CheckTime += Time.deltaTime;
            if (CheckTime >= DelaySpawnTime)
            {
                Debug.Log(DelaySpawnTime);
                CheckTime = 0;
                for (int n = 0; n < SimulataneousCount; n++)
                {
                    int monsterIndex;
                    string monsterName;

                    // 10% 확률로 뮤탄트 소환, 90% 확률로 좀비 소환
                    if (Random.value < 0.1f && !SpawnEnemys.Exists(monster => monster.GetComponent<Monster>()?.MonsterType == eMONSTERTYPE.eMONSTERTYPE_MUTANT)) //Exists 이 메서드는 리스트 내에 주어진 조건을 만족하는 요소가 하나라도 있는지 확인
                    {
                        monsterIndex = (int)eMONSTERTYPE.eMONSTERTYPE_MUTANT;
                        monsterName = Shared.SharedTableManager.MonsterInfo.Get(monsterIndex).PrefabName;
                    }
                    else
                    {
                        monsterIndex = (int)eMONSTERTYPE.eMONSTERTYPE_ZOMBIE1;
                        monsterName = Shared.SharedTableManager.MonsterInfo.Get(monsterIndex).PrefabName;
                    }
                    Debug.Log(DelaySpawnTime);
                    GameObject monsterObj = MonsterFactroyObj.CreateObj(monsterIndex, monsterName);
                    if (monsterObj != null)
                    {
                        Monster obj = monsterObj.GetComponent<Monster>();
                        SpawnEnemys.Add(monsterObj);
                        if (obj != null)
                        {
                            obj.InitSetData(monsterIndex, MonsterFactroyObj.Startindex, MonsterFactroyObj.WayPointList, RoammingType);
                        }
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

    public void InitializeMonsterPool(int monsterIndex, int count)
    {
        GameObject monsterPrefab = Shared.SharedResPoolManager.GetCharPrefab(Shared.SharedTableManager.MonsterInfo.Get(monsterIndex).PrefabName);
        Debug.Log(monsterPrefab);
        MonsterFactroyObj.SetObject(monsterPrefab, monsterIndex, count);
    }

    public void DestroySpawnObj()
    {
        IsEnable = false;
    }
    

}
// 중복if문에서는 우선순위 확인
// 게임만들때 가시적으로 도구 추천해주심 Gizoms
