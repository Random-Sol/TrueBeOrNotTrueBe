using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class AIMonster : AIBase
{
    [Header("제어 정보")]
    [SerializeField] protected float WalkSpeed = 1f;
    [SerializeField] protected float RunSpeed = 4.5f;
    [SerializeField] protected float MaxWaitTime = 12f;
    [SerializeField] protected float MinWaitTime = 4.2f;
    [SerializeField] protected float AttackDistance = 2.5f;
    
    //테스트
    [SerializeField] eANITYPECHAR type;
    [SerializeField] NavMeshAgent agent;
    // 참조
    protected Transform TargetPlayer;
    protected NavMeshAgent NavAgent;
    protected Rigidbody MonsterRigidbody;
    private float TimetoReceiveDamage = 0.3f;
    private float CheckTimetoReceiveDamage;
    private UIFactory UIFactoryObj;


    // 정보
    protected bool IsHead;
    protected int WaitSelectRate = 55;
    protected int NextIndex;
    protected bool IsSelectAct;
    protected float NowWaitTime;
    protected bool IsReverse;
    protected int NextAttackID;
    protected float DistanceToPlayer;
    private bool IsDeadAct;

    private float TimetoWalkTime;
	public EnemyFactoryManager OriginFactory { get; set; }

	public override void Init()
    {
        TargetPlayer = Shared.SharedIngameManager.PlayerObj.transform;
        MonsterObj = GetComponent<Monster>();
        AniController = GetComponent<Animator>();
        NavAgent = GetComponent<NavMeshAgent>();
        MonsterRigidbody = GetComponent<Rigidbody>();
        //
        agent = NavAgent;
        //
        NavAgent.enabled = true;
        MonsterObj.enabled = true;
		IsDeadAct = false;

        UIFactoryObj = Shared.SharedUIManager.UIFactoryObj;
		int index = Shared.SharedTableManager.UIPrefab.Get(16).Index;
		GameObject obj = Shared.SharedResPoolManager.GetUIPreFab(Shared.SharedTableManager.UIPrefab.Get(index).PrefabName);
		UIFactoryObj.SetObject(obj, index, 5, MonsterObj.MonUiMiniStatWnd.transform);
	}

    public virtual void Hitting(eHITPOSTYPE _Hitpos, int _Damage, Transform _Target)
    {
        int finalDam = _Damage;
        if (TargetPlayer == null)
        {
            TargetPlayer = _Target;
        }
        if (_Hitpos == eHITPOSTYPE.HITPOSTYPE_HEAD)
        {
            finalDam += DefineEnums.DefineUtility._criticalMagnificaiton;
        }
        //MonsterObj.CharNowHP -= ((finalDam - MonsterObj.FinishedDefence) < 0) ? 1 : finalDam;
        StartCoroutine(TakeDamage(finalDam));


		GameObject damagePopupObj = UIFactoryObj.GetObject(Shared.SharedTableManager.UIPrefab.Get(16).PrefabName, 16);
        Debug.Log(damagePopupObj);
		DamagePopUP damagePopup = damagePopupObj.GetComponent<DamagePopUP>();
		Debug.Log(damagePopup);
		if (!damagePopup.gameObject.activeSelf)
			damagePopup.gameObject.SetActive(true);
		Debug.Log(damagePopupObj.activeSelf);

		

		damagePopup.Setup(finalDam);

        if (DistanceToPlayer <= AttackDistance)
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_ATTACK); // 공격 시작하는 내용
        }
        else
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_RUN);// 플레이어에게 이동하는 내용
            NavAgent.SetDestination(TargetPlayer.position);   
        }
    }


    public void StartAttack(int _Id)
    {
        if (Shared.SharedIngameManager.PlayerObj.IsDead)
            { return; }
        MonsterObj.ZoneList[_Id].ZoneOnOff(true);
    }

    public void EndAttack(int _Id)
    {
        if (Shared.SharedIngameManager.PlayerObj.IsDead)
            { return; }
        if (MonsterObj.IsDead)
        {
            return;
        }
        MonsterObj.ZoneList[_Id].ZoneOnOff(false);
        if (Vector3.Distance(TargetPlayer.position, transform.position) <= AttackDistance)
        {
            NextAttackID = Random.Range(0, MonsterObj.ZoneList.Count);
            AniController.SetInteger("AttackID", NextAttackID);
        }
        else
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_RUN);// 플레이어에게 이동하는 내용
            NavAgent.SetDestination(TargetPlayer.position);
        }
    }

    protected virtual Vector3 GetNextPosition()
    {
        if (MonsterObj.RoammingList == null || MonsterObj.RoammingList.Count == 0)
        {
            Debug.LogWarning("RoammingList가 비어 있습니다.");
            return transform.position; // 현재 위치 반환
        }

        int index = -1;
        switch (MonsterObj.MyRoamType)
        {
            case eROAMMINGTYPE.eROAMMINGTYPE_RANDOMINDEX:
                do
                {
                    index = Random.Range(0, MonsterObj.RoammingList.Count);
                } while (index == NextIndex);
                NextIndex = index;
                break;
            case eROAMMINGTYPE.eROAMMINGTYPE_INORDERROOP:
                NextIndex = (NextIndex + 1) % MonsterObj.RoammingList.Count;
                break;
            case eROAMMINGTYPE.eROAMMINGTYPE_BACKNFORTH:
                if (IsReverse)
                {
                    if (--NextIndex < 0)
                    {
                        NextIndex = 1;
                        IsReverse = false;
                    }
                }
                else
                {
                    if (++NextIndex >= MonsterObj.RoammingList.Count)
                    {
                        NextIndex = MonsterObj.RoammingList.Count - 2;
                        IsReverse = true;
                    }
                }
                break;
            default:
                Debug.LogWarning("알 수 없는 Roam Type입니다.");
                return transform.position; // 기본값 반환
        }

        Vector3 targetPos = MonsterObj.RoammingList[NextIndex];

        Vector2 randomOffset = Random.insideUnitCircle * 1.5f;
        return targetPos + new Vector3(randomOffset.x, 0, randomOffset.y);
    }

    public override void UpdateAI()
    {
        if (MonsterObj.IsDead)
        {
            if(IsDeadAct)
                Death();
			return;
        }
        
        CheckTimetoReceiveDamage += Time.deltaTime;
        TimetoWalkTime += Time.deltaTime;
        if (TargetPlayer != null)
        {
            TargetPlayer.position = Shared.SharedIngameManager.PlayerObj.transform.position;
            DistanceToPlayer = Vector3.Distance(transform.position, TargetPlayer.position);
        }

        base.UpdateAI();

        if (!IsSelectAct)
        {
            DecideNextAction();
        }
    }

    protected void DecideNextAction()
    {
        int number = Random.Range(0, 100);
        if (number < WaitSelectRate)
        {
            NowWaitTime = Random.Range(MinWaitTime, MaxWaitTime);
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_IDLE);
        }
        else
        {
            NavAgent.destination = GetNextPosition();
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_WALK);
        }
        IsSelectAct = true;
    }

    private void MoveToTarget(Vector3 _TargetPosition, float _Speed, float _AttackDistance)
    {
        NavAgent.speed = _Speed;
        NavAgent.stoppingDistance = _AttackDistance;
        NavAgent.SetDestination(_TargetPosition);
    }

    protected override void Idle()
    {
        if (MonsterObj.MonsterType == eMONSTERTYPE.eMONSTERTYPE_MUTANT)
        {
            if ((NowWaitTime -= Time.deltaTime) <= 0)
            {
                IsSelectAct = false;
                AniController.SetInteger("IdleID", Random.Range(0, 2));
            }
        }
        else
        {
            if ((NowWaitTime -= Time.deltaTime) <= 0)
            {
                IsSelectAct = false;
                AniController.SetInteger("IdleID", Random.Range(0, 1));
            }
        }
    }
    protected override void Walk()
    {
        MoveToTarget(NavAgent.destination, WalkSpeed, 0);

        if (NavAgent.remainingDistance <= NavAgent.stoppingDistance)
        {
            IsSelectAct = false;
        }
        else if (TimetoWalkTime >= MaxWaitTime - MinWaitTime) 
        {
            NavAgent.destination = GetNextPosition();
            TimetoWalkTime = 0;
        }
    }

    protected override void Run()
    {
        MoveToTarget(TargetPlayer.position, RunSpeed, AttackDistance);

        if (DistanceToPlayer <= NavAgent.stoppingDistance)
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_ATTACK);
        }
    }

    protected override void Attack()
    {
        if (Shared.SharedIngameManager.PlayerObj.IsDead)
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_WALK);
            GetNextPosition();
            return;
        }
        if (DistanceToPlayer <= NavAgent.stoppingDistance)
        {
            transform.LookAt(TargetPlayer); // 밀려서 옆으로 빠질수도있으니깐 계속 플레이어방향을 보게한다.
            AniController.SetInteger("AttackID", Random.Range(0, MonsterObj.ZoneList.Count));
        }
        else
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_RUN);
            NavAgent.SetDestination(TargetPlayer.position);
        }
    }
    protected override void Death()
    {
		
		AniController.SetTrigger("DeadAct");
        NavAgent.enabled = false;
        MonsterObj.enabled = false;
        MonsterObj.IsDead = true;
        IsDeadAct = false;
    }

	private IEnumerator ReturnToPoolAfterDelay(float delay)
	{
		yield return new WaitForSeconds(delay);

		if (this.OriginFactory != null)
		{
			this.OriginFactory.ReturnToPool(gameObject);
		}
		else
		{
			gameObject.SetActive(false);
		}
        ResetMonster();
	}

	private void ResetMonster()
    {
        // 몬스터 상태 초기화
        MonsterObj.CharNowHP = MonsterObj.FullHp;
        MonsterObj.IsDead = false;
        NavAgent.enabled = true;
        MonsterObj.enabled = true;
		IsDeadAct = false;

		// 센서 재활성화
		for (int n = 0; n < MonsterObj.SensorList.Count; n++)
        {
            MonsterObj.SensorList[n].EnableTrigger();
        }
        ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_IDLE);
    }

    private IEnumerator TakeDamage(int _FinalDam)
    {
		if (MonsterObj.IsDead)
			yield break;

		float tickDam = 0;
        float damagePerTick = _FinalDam / 10f; // 데미지를 10번에 나눠서 처리
        float delayPerTick = 0.1f; // 각 tick마다의 대기 시간

        while (tickDam < _FinalDam && !MonsterObj.IsDead)
        {
            int remainingDamage = _FinalDam - (int)tickDam;
            int actualDamage = Mathf.Min((int)damagePerTick, remainingDamage);

            int damageToApply = ((actualDamage - MonsterObj.FinishedDefence) < 0) ? 1 : actualDamage;
            MonsterObj.CharNowHP -= damageToApply;

			if (MonsterObj.CharNowHP <= 0)
			{
				MonsterObj.CharNowHP = 0;
				for (int n = 0; n < MonsterObj.SensorList.Count; n++)
				{
					MonsterObj.SensorList[n].DisableTrigger();
				}
                foreach (DamageDetectZone zone in MonsterObj.ZoneList)
                {
					zone.ZoneOnOff(true);
				}
				MonsterObj.MonUiMiniStatWnd.SetRate(MonsterObj.HpRate);
				ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_DEATH);
				IsDeadAct = true;
				StartCoroutine(ReturnToPoolAfterDelay(DefineEnums.DefineUtility._timeDisapperBody));
				TargetPlayer.GetComponent<Player>().TakeXp(MonsterObj.GiveXp);
				Shared.IngameManager.AddKill(MonsterObj.MonsterType);
                Shared.SharedIngameManager.ItemManager.DropItem(MonsterObj.MonsterType, this.transform);
                MonsterObj.IsDead = true;
				break;
			}
				
            tickDam += actualDamage; // 실제로 적용된 데미지를 tickDam에 추가
            MonsterObj.MonUiMiniStatWnd.SetRate(MonsterObj.HpRate); // UI 업데이트

			yield return new WaitForSeconds(delayPerTick); // 일정한 대기 시간
        }
    }
}
// https://daekyoulibrary.tistory.com/entry/Unity-3D-%EC%95%A0%EB%8B%88%EB%A9%94%EC%9D%B4%EC%85%98-%EB%A3%A8%ED%8A%B8-%EB%AA%A8%EC%85%98Root-Motion%EC%9D%B4-%ED%8A%B8%EB%9E%9C%EC%8A%A4%ED%8F%BCTransform-%EA%B0%92%EC%9D%84-%EB%B3%80%EA%B2%BD-%EC%8B%9C%ED%82%A4%EB%A9%B0-%EB%B0%9C%EC%83%9D%ED%95%9C-%EB%B2%84%EA%B7%B8
// 애니메이션 끝난 후 자동으로 이동하던거 이거보고 고침
// 2025 01 25 여기에[ 일정이상시간동안 목적지에 도착하지못하면 다음 목적지 값을 가져오게 만들어야한다.