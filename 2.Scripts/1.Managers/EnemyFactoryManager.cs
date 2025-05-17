using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;
using System.Linq;

public class EnemyFactoryManager : MonoBehaviour
{
    [Header("Sqawn Param")] // 스폰을 하기위한 값들
    // 위치(와 방향은 한몸), 몹의 종류, 소환에 필요한 시간, 최대 소환 개수, // 로밍포인트를 만들어둔다 일반적으로(움직임의 경로같은)
    [SerializeField] int MaximumSpawnCount = 10;
    [SerializeField] float DelaySpawnTime = 3f;
    [SerializeField] int LimitGenCount = 3;
    [SerializeField] int SimulataneousCount = 2; // 동시 생성 개수
    [SerializeField] eROAMMINGTYPE RoammingType;
    // 10 초마다 한마리씩 생성 생성되어있으면 생성되면 안됨 지워진 시점으로부터 10초있다가 생성 //참조하던것이 없어지면 변수에는 null이 남는다.
    public float DetectRadius = 50f; // 감지 범위
    public LayerMask PlayerLayer; // 플레이어 레이어
    private bool IsPlayerInRange = false;

    GameObject SpawnPrefab;
    List<GameObject> SpawnEnemys;
    List<Vector3> WayPointList;
    
    public MonsterFactroy MonsterFactroyObj { get; private set; }

    public 

    string CharName;
    int SpawnObjIndex; 
    float CheckTime;
    bool IsEnable;

    private void Start()
    {
        MonsterFactroyObj = new MonsterFactroy();
        MonsterFactroyObj.FactoryParent = this.transform;
        
    }
    
    void Update()
    {
        if (Shared.IngameManager.CurrentState != eINGAMESTATE.eINGAMESTATE_PLAY)
        {
            return;
        }

        if (this.IsPlayerInRange)
        {
            Spawnobj();
        }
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

        PlayerLayer = 1 << LayerMask.NameToLayer("Player");
        StopCoroutine(PlayerDetectionRoutine());
        StartCoroutine(PlayerDetectionRoutine());
    }
    
    void LateUpdate()
    {
        //if (Shared.IngameManager.CurrentState != eINGAMESTATE.eINGAMESTATE_PLAY)
        //{
        //    return;
        //}
        //if (SpawnEnemys.Count > 0)
        //{
        //    for (int n = 0; n < SpawnEnemys.Count; n++)
        //    {
        //        if (SpawnEnemys[n] == null)
        //        {
        //            SpawnEnemys.RemoveAt(n);
        //            break;
        //        }
        //    }
        //}
    }

    public void Spawnobj()
    {
		if (MaximumSpawnCount <= 0) 
            return;

		CheckTime += Time.deltaTime;
        if (CheckTime >= DelaySpawnTime)
        {
            CheckTime = 0;
			int activeCount = GetActiveMonsterCount();
            


			if (activeCount >= LimitGenCount)
			{
				Debug.Log($"최대 동시 생성 수 도달: {activeCount}/{LimitGenCount}");
                
				return;
			}
			Debug.Log($": {activeCount}/{LimitGenCount}");
			int spawnCount = Mathf.Min(SimulataneousCount, MaximumSpawnCount, LimitGenCount - activeCount);
			//for (int n = 0; n < spawnCount; n++)
			while (SpawnEnemys.Count <  LimitGenCount && MaximumSpawnCount > 0)
			{
				if (activeCount >= LimitGenCount) 
                    break;

				int monsterIndex;
                string monsterName;

                // 10% 확률로 뮤탄트 소환, 90% 확률로 좀비 소환
                if (Random.value <= 0.1f && !SpawnEnemys.Exists(monster => monster.GetComponent<Monster>()?.MonsterType == eMONSTERTYPE.eMONSTERTYPE_MUTANT)) //Exists 이 메서드는 리스트 내에 주어진 조건을 만족하는 요소가 하나라도 있는지 확인
                {
                    monsterIndex = (int)eMONSTERTYPE.eMONSTERTYPE_MUTANT;
                }
                else
                {
                    monsterIndex = (int)eMONSTERTYPE.eMONSTERTYPE_ZOMBIE1;
                }
				monsterName = Shared.SharedTableManager.MonsterInfo.Get(monsterIndex).PrefabName;
				GameObject monsterObj = MonsterFactroyObj.CreateObj(monsterIndex, monsterName);
				AIMonster monsterComponent = monsterObj.GetComponent<AIMonster>();
				monsterComponent.OriginFactory = this; // 핵심 연결
				if (monsterObj != null)
				{
					// 몬스터 활성화 및 초기화
					Monster obj = monsterObj.GetComponent<Monster>();
					obj.InitSetData(monsterIndex, MonsterFactroyObj.Startindex,
									MonsterFactroyObj.WayPointList, RoammingType);

					// 리스트 관리
					if (!SpawnEnemys.Contains(monsterObj))
						SpawnEnemys.Add(monsterObj);

					MaximumSpawnCount--;
					Debug.Log($"몬스터 생성: {monsterIndex} (남은 생성 횟수: {MaximumSpawnCount})");
				}
			}
        }
    }

    public void InitializeMonsterPool(int monsterIndex, int count)
    {
        GameObject monsterPrefab = Shared.SharedResPoolManager.GetCharPrefab(Shared.SharedTableManager.MonsterInfo.Get(monsterIndex).PrefabName);
        MonsterFactroyObj.SetObject(monsterPrefab, monsterIndex, count);
    }

    private void OnDrawGizmos()  // 기즈모로 범위 시각화
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, DetectRadius);
    }


	private void CheckPlayerInRange()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, DetectRadius, PlayerLayer);
        if (colliders.Length > 0 && !IsPlayerInRange)
        {
            IsPlayerInRange = true;
        }
        else if (colliders.Length == 0 && IsPlayerInRange)
        {
            IsPlayerInRange = false;
        }
    }

    private IEnumerator PlayerDetectionRoutine()
    {
        while (IsEnable) // IsEnable로 체크하여 StopSpawnObj에서 중단 가능
        {
            if (Shared.IngameManager.CurrentState == eINGAMESTATE.eINGAMESTATE_PLAY)
            {
                CheckPlayerInRange();
            }
            yield return new WaitForSeconds(0.5f);
        }
    }

    public void StopSpawnObj()
    {
        //IsEnable = false;
        //StopCoroutine(PlayerDetectionRoutine());
    }

	private int GetActiveMonsterCount()
	{
		int count = 0;
		foreach (var monster in SpawnEnemys)
		{
			if (monster != null && monster.activeInHierarchy)
			{
                count = SpawnEnemys.Count;
			}
		}
		return count;
	}

	public void ReturnToPool(GameObject monster)
	{
		if (SpawnEnemys.Contains(monster))
		{
			SpawnEnemys.Remove(monster);
			monster.SetActive(false);
		}
	}
}

// 중복if문에서는 우선순위 확인
// 게임만들때 가시적으로 도구 추천해주심 Gizoms
