using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIMutant : AIMonster
{
    [Header("제어 정보")]
    [SerializeField] float WalkSpeed = 1f;
    [SerializeField] float RunSpeed = 4.5f;
    [SerializeField] float MaxWaitTime = 12f;
    [SerializeField] float MinWaitTime = 4.2f;
    [SerializeField] float AttackDistance = 2.5f;

    // 참조
    Transform TargetPlayer;


    // 정보
    ePERSONALITYTYPE PType;
    bool IsHead;
    int WaitSelectRate = 55;
    int NextIndex;
    bool IsSelectAct;
    float NowWaitTime;
    bool IsReverse;
    int NextAttackID;

    void Awake()
    {
        base.Init();
    }

    void Update() 
    {
        UpdateAI();
    }

    public override void Init()
    {
        TargetPlayer = Shared.SharedIngameManager.PlayerObj.transform;
        MonsterObj = GetComponent<Monster>();
        AniController = GetComponentInChildren<Animator>();
        NavAgent = GetComponentInChildren<NavMeshAgent>();
    }

    public override void SetPosition(Vector3 _Pos)
    {
        base.SetPosition(_Pos);
    }

    public override void Hitting(eHITPOSTYPE _Hitpos, int _Damage, Transform _Target)
    {
        base.Hitting(_Hitpos, _Damage, _Target);
    }


    public void StartAttack(int _Id)
    {
        MonsterObj.ZoneList[_Id].ZoneOnOff(true);
    }

    public void EndAttack(int _Id)
    {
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

    Vector3 GetNextPosition()  // 여기서 로밍포인트를 해야한다.
    {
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
                if (++NextIndex >= MonsterObj.RoammingList.Count)
                {
                    NextIndex = 0;
                }
                break;
            case eROAMMINGTYPE.eROAMMINGTYPE_INORDERONE:
                if (++NextIndex >= MonsterObj.RoammingList.Count)
                {
                    WaitSelectRate = 100;
                    NextIndex = MonsterObj.RoammingList.Count - 1;
                    //return _roammingList[0]; 내가 한것
                }
                break;
            case eROAMMINGTYPE.eROAMMINGTYPE_BACKNFORTH:  // 끝까지 갔다가 끝에서 처음으로 돌아왔다가 하는것을 만들어야함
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
        }
        return MonsterObj.RoammingList[NextIndex];

    }

    public override void ChangeAniStateFromType(eANITYPECHAR _Type) // 
    {
        if (MonsterObj.IsDead)
        {
            return;
        }

        switch (_Type)
        {
            case eANITYPECHAR.eANITYPECHAR_IDLE:
                AniController.SetInteger("IdleID", Random.Range(0, 2));
                break;
            case eANITYPECHAR.eANITYPECHAR_WALK:
                NavAgent.speed = WalkSpeed;
                NavAgent.stoppingDistance = 0;
                break;
            case eANITYPECHAR.eANITYPECHAR_RUN:
                NavAgent.speed = RunSpeed;
                NavAgent.stoppingDistance = AttackDistance;
                break;
            case eANITYPECHAR.eANITYPECHAR_ATTACK:
                AniController.SetInteger("AttackID", Random.Range(0, 1));
                break;

            case eANITYPECHAR.eANITYPECHAR_DEATH:
                AniController.SetTrigger("DeadAct");
                NavAgent.enabled = false;
                MonsterObj.IsDead = true;
                break;
        }
        AniController.SetInteger("AniState", (int)_Type);

        NowAniType = _Type;
    }

    public override void UpdateAI()
    {
        base.UpdateAI();
        //if (Vector3.Distance(transform.position, _roammingList[_nextIndex]) <= (_navAgent.speed * Time.deltaTime)) 이게 전에 배운거


        if (TargetPlayer != null)
        {
            TargetPlayer.position = Shared.SharedIngameManager.PlayerObj.transform.position;
        }

        if (!IsSelectAct)
        {
            int number = Random.Range(0, 100); // 정수는 이상 미만
            if (number < WaitSelectRate)
            {
                //대기
                NowWaitTime = Random.Range(MinWaitTime, MaxWaitTime); // 실수일경우 이상 이하
                ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_IDLE);
                //Debug.LogFormat("IDLE({0})초", _nowAniType);
            }
            else
            {
                NavAgent.destination = GetNextPosition(); //이동
                ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_WALK);
            }
            IsSelectAct = true;
        }

    }

    protected override void Idle()
    {
        base.Idle();
        if ((NowWaitTime -= Time.deltaTime) <= 0)
        {
            IsSelectAct = false;
        }
    }
    protected override void Walk()
    {
        base.Walk();
        if (NavAgent.remainingDistance <= NavAgent.stoppingDistance)  //remainingDistance 는 남은거리 stoppingDistance 는 멈추는거리 stoppingDistance = 0 
        {
            IsSelectAct = false;
        }
    }
    protected override void Run()
    {
        base.Run();
        if (NavAgent.remainingDistance <= NavAgent.stoppingDistance)
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_ATTACK);
        }
        else
        {
            NavAgent.SetDestination(TargetPlayer.position);
        }
    }
    protected override void Attack()
    {
        base.Attack();
        if (NavAgent.remainingDistance <= NavAgent.stoppingDistance)
        {
            transform.LookAt(TargetPlayer); // 밀려서 옆으로 빠질수도있으니깐 계속 플레이어방향을 보게한다.
        }
        else
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_RUN);
            NavAgent.SetDestination(TargetPlayer.position);
        }
    }
}
