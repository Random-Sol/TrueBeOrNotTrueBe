using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;
using UnityEngine.AI;

public class Monster : CharacterBase
{


    public void InitStart(string _Name, int _Atk, int _Def, int _Hp)
    {
        Name = _Name;
        Hp = _Hp;
        Atk = _Atk;
        Def = _Def;
    }

    [Header("제어 정보")]
    [SerializeField] float WalkSpeed = 1f;
    [SerializeField] float RunSpeed = 4.5f;
    [SerializeField] float MaxWaitTime = 12f;
    [SerializeField] float MinWaitTime = 4.2f;
    [SerializeField] float AttackDistance = 2.5f;
    //[SerializeField] float _speedScale = 1;
    [Header("구성 정보")]
    [SerializeField] Transform RootZone;
    [SerializeField] UIMainStatusWindow UiMiniStatWnd;

    // 참조
    AIMonster AIMonsterObj;
    Transform TargetPlayer;
    public List<Vector3> RoammingList { get; set; }
    public List<StrikeDetectSensor> SensorList { get; set; }
    public List<DamageDetectZone> ZoneList { get; set; }
    //Animator AniController; // 애니메이션을 하기 위해 스키니드 메쉬 랜더러가 필요하다.
    //NavMeshAgent NavAgent;  // 네비게이션의 제일 중요 요소는 맵 정보이다. 정확한 맵정보가 중요. 기본 맵 정보는 다음이 만들었다. // 네비게이션 오브젝트는 메쉬랜더러가 필요하다.


    // 정보
    public eROAMMINGTYPE MyRoamType { get; set; }
    int WaitSelectRate = 55;
    int NextIndex;

    // 스텟
    public int GiveXp { get; set; }

    public override float HpRate { get { return (float)NowHP / Hp; } }
    public override string MyName { get { return Name; } }
    public override int FinishedDamage { get { return Atk; } }
    public override int FinishedDefence { get { return Def; } }
    public override int CharNowHP { get { return NowHP; } set { NowHP = value; } }
    public UIMainStatusWindow MonUiMiniStatWnd { get { return UiMiniStatWnd; } }

    //public bool MonsterIsDead {  }

    void Update()
    {
        //switch (NowAniType)
        //{
        //    case eANITYPECHAR.eANITYPECHAR_IDLE:
        //        if ((NowWaitTime -= Time.deltaTime) <= 0)
        //        {
        //            IsSelectAct = false;
        //        }
        //        break;
        //    case eANITYPECHAR.eANITYPECHAR_WALK:
        //        if (NavAgent.remainingDistance <= NavAgent.stoppingDistance)  //remainingDistance 는 남은거리 stoppingDistance 는 멈추는거리 stoppingDistance = 0 
        //        {
        //            IsSelectAct = false;
        //        }
        //        break;
        //    case eANITYPECHAR.eANITYPECHAR_RUN:
        //        if (NavAgent.remainingDistance <= NavAgent.stoppingDistance)  //remainingDistance 는 남은거리 stoppingDistance 는 멈추는거리 stoppingDistance = 0 
        //        {
        //            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_ATTACK);
        //        }
        //        else
        //        {
        //            NavAgent.SetDestination(TargetPlayer.position);
        //        }
        //        break;
        //    case eANITYPECHAR.eANITYPECHAR_ATTACK:
        //        if (NavAgent.remainingDistance <= NavAgent.stoppingDistance)
        //        {
        //            transform.LookAt(TargetPlayer); // 밀려서 옆으로 빠질수도있으니깐 계속 플레이어방향을 보게한다.
        //        }
        //        else
        //        {
        //            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_RUN);
        //            NavAgent.SetDestination(TargetPlayer.position);
        //        }
        //        break;
        //}
        ////if (Vector3.Distance(transform.position, _roammingList[_nextIndex]) <= (_navAgent.speed * Time.deltaTime)) 이게 전에 배운거


        //ProcessAISelect();
    }

    public void InitSetData(int _Charindex, int _StartIdx, List<Vector3> _Points, eROAMMINGTYPE _Type)
    {
        AIMonsterObj = GetComponent<AIMonster>();
        //string name = Shared.SharedGameTableManager.Get(TableName.CharacterInfoTable).ToS(_Charindex, CharacterInfoTable.Index.CharName.ToString());  // 테이블에서 이름을 가져오는것
        //int att = Shared.SharedGameTableManager.Get(TableName.CharacterInfoTable).ToI(_Charindex, CharacterInfoTable.Index.Att.ToString());
        //int def = Shared.SharedGameTableManager.Get(TableName.CharacterInfoTable).ToI(_Charindex, CharacterInfoTable.Index.Def.ToString());
        //int hp = Shared.SharedGameTableManager.Get(TableName.CharacterInfoTable).ToI(_Charindex, CharacterInfoTable.Index.HP.ToString());
        
        string name = Shared.SharedTableManager.MonsterInfo.Get(_Charindex).CharName;  // 테이블에서 이름을 가져오는것 // 갑자기 한글이름이 깨진다 왜지? 폰트 다시만들어써도 안됨.
        
        int att = Shared.SharedTableManager.MonsterInfo.Get(_Charindex).Att;
        int def = Shared.SharedTableManager.MonsterInfo.Get(_Charindex).Def;
        int hp = Shared.SharedTableManager.MonsterInfo.Get(_Charindex).HP;

        InitStart(name, att, def, hp);
        NowHP = hp;

        GiveXp = Shared.SharedTableManager.MonsterInfo.Get(_Charindex).Exp;

        RoammingList = _Points;
        string personality = Shared.SharedTableManager.MonsterInfo.Get(_Charindex).Personality; //테이블에서 타입을 가져오는것

        MyRoamType = _Type;
        WaitSelectRate = GetPerType(personality);
        NextIndex = _StartIdx;

        SensorList = new List<StrikeDetectSensor>();
        StrikeDetectSensor[] sensor = gameObject.GetComponentsInChildren<StrikeDetectSensor>(); // 여러개의 컴포넌트를 저장하고 컴포넌트를 주입하는법
        foreach (StrikeDetectSensor sds in sensor)
        {
            sds.InitSet(AIMonsterObj);
            SensorList.Add(sds);
        }
        ZoneList = new List<DamageDetectZone>();
        for (int n = 0; n < RootZone.childCount; n++)
        {
            DamageDetectZone zone = RootZone.GetChild(n).GetComponent<DamageDetectZone>();
            zone.IniteSet(this);
            zone.ZoneOnOff(false);
            ZoneList.Add(zone);
        }

        UiMiniStatWnd.InitData(Name);
        UiMiniStatWnd.WindowVisible(false);
    }

    //public void SetPosition(Vector3 _Pos)
    //{
    //    NavAgent.SetDestination(_Pos);
    //    //SetSpeedScale(_speedScale);
    //    ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_WALK);
    //}

    //public void Hitting(eHITPOSTYPE _Hitpos, int _Damage, Transform _Target)
    //{
    //    int finalDam = _Damage;
    //    if (TargetPlayer == null)
    //    {
    //        TargetPlayer = _Target;
    //    }
    //    if (_Hitpos == eHITPOSTYPE.HITPOSTYPE_HEAD)
    //    {
    //        // 원샷에 해당하는 내용
    //        finalDam += DefineUtility._criticalMagnificaiton;
    //        TargetPlayer.GetComponent<Player>().TakeXp(GiveXp);
    //    }
    //    NowHP -= ((finalDam -= FinishedDamage) < 0) ? 1 : finalDam;

    //    if (NowHP <= 0)
    //    {
    //        NowHP = 0;
    //        UiMiniStatWnd.SetRate(HpRate);
    //        //ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_DEATH);
    //        for (int n = 0; n < SensorList.Count; n++)
    //        {
    //            SensorList[n].DisableTrigger();
    //        }
    //        Destroy(gameObject, DefineUtility._timeDisapperBody);
    //        TargetPlayer.GetComponent<Player>().TakeXp(GiveXp);
    //        Shared.IngameManager.AddKill();
    //        return;
    //    }
    //    UiMiniStatWnd.SetRate(HpRate); // 맞을때 hp가 보이게하는 것

    //    if (Vector3.Distance(TargetPlayer.position, transform.position) <= AttackDistance)
    //    {
    //        // 공격 시작하는 내용
    //        //ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_ATTACK);
    //    }
    //    else
    //    {
    //        //ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_RUN);// 플레이어에게 이동하는 내용
    //        NavAgent.SetDestination(TargetPlayer.position);                                       // 링크 주변과 이어져 상호작용하는게 있다.ex 주변적도 같이 공격하는 등
    //    }
    //    //Debug.Log(hispos);
    //}

    //void SetSpeedScale(float _Scale)
    //{
    //    NavAgent.speed = WalkSpeed * _Scale;
    //    AniController.speed = WalkSpeed * _Scale;
    //}

    //public void StartAttack(int _Id)
    //{
    //    ZoneList[_Id].ZoneOnOff(true);
    //}

    //public void EndAttack(int _Id)
    //{
    //    ZoneList[_Id].ZoneOnOff(false);
    //    NextAttackID = Random.Range(0, ZoneList.Count);
    //    AniController.SetInteger("AttackID", NextAttackID);
    //}

    //Vector3 GetNextPosition()  // 여기서 로밍포인트를 해야한다.
    //{
    //    int index = -1;
    //    switch (MyRoamType)
    //    {
    //        case eROAMMINGTYPE.eROAMMINGTYPE_RANDOMINDEX:

    //            do
    //            {
    //                index = Random.Range(0, RoammingList.Count);

    //            } while (index == NextIndex);
    //            NextIndex = index;
    //            break;
    //        case eROAMMINGTYPE.eROAMMINGTYPE_INORDERROOP:
    //            if (++NextIndex >= RoammingList.Count)
    //            {
    //                NextIndex = 0;
    //            }
    //            break;
    //        case eROAMMINGTYPE.eROAMMINGTYPE_INORDERONE:
    //            if (++NextIndex >= RoammingList.Count)
    //            {
    //                WaitSelectRate = 100;
    //                NextIndex = RoammingList.Count - 1;
    //                //return _roammingList[0]; 내가 한것
    //            }
    //            break;
    //        case eROAMMINGTYPE.eROAMMINGTYPE_BACKNFORTH:  // 끝까지 갔다가 끝에서 처음으로 돌아왔다가 하는것을 만들어야함

    //            {
    //                //int srt = 0;
    //                //int last = 1;
    //                //if (_nextIndex == srt)
    //                //{
    //                //    _nextIndex = last;
    //                //}
    //                //else
    //                //{
    //                //    _nextIndex = srt;
    //                //}
    //            } // 내가한것
    //            if (IsReverse)
    //            {
    //                if (--NextIndex < 0)
    //                {
    //                    NextIndex = 1;
    //                    IsReverse = false;
    //                }
    //            }
    //            else
    //            {
    //                if (++NextIndex >= RoammingList.Count)
    //                {
    //                    NextIndex = RoammingList.Count - 2;
    //                    IsReverse = true;
    //                }
    //            }
    //            break;
    //    }

    //    return RoammingList[NextIndex];

    //}

    //void ProcessAISelect()
    //{
    //    if (!IsSelectAct)
    //    {
    //        int number = Random.Range(0, 100); // 정수는 이상 미만
    //        if (number < WaitSelectRate)
    //        {
    //            //대기
    //            NowWaitTime = Random.Range(MinWaitTime, MaxWaitTime); // 실수일경우 이상 이하
    //            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_IDLE);
    //            //Debug.LogFormat("IDLE({0})초", _nowAniType);
    //        }
    //        else
    //        {
    //            NavAgent.destination = GetNextPosition(); //이동
    //            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_WALK);
    //        }
    //        IsSelectAct = true;
    //    }
    //}

    //public void ChangeAniStateFromType(eANITYPECHAR _Type)
    //{
    //    if (IsDead)
    //    {
    //        return;
    //    }

    //    switch (_Type)
    //    {
    //        case eANITYPECHAR.eANITYPECHAR_IDLE:
    //            AniController.SetInteger("IdleID", Random.Range(0, 2)); // 나중에 수정해야함
    //            break;
    //        case eANITYPECHAR.eANITYPECHAR_WALK:
    //            NavAgent.speed = WalkSpeed;
    //            NavAgent.stoppingDistance = 0;
    //            break;
    //        case eANITYPECHAR.eANITYPECHAR_RUN:
    //            NavAgent.speed = RunSpeed;
    //            NavAgent.stoppingDistance = AttackDistance;
    //            break;
    //        case eANITYPECHAR.eANITYPECHAR_ATTACK:
    //            AniController.SetInteger("AttackID", 1);
    //            break;

    //        case eANITYPECHAR.eANITYPECHAR_DEATH:
    //            AniController.SetTrigger("DeadAct");
    //            AniController.SetBool("IsHDead", IsHead);
    //            NavAgent.enabled = false;
    //            break;
    //    }
    //    AniController.SetInteger("AniState", (int)_Type);

    //    NowAniType = _Type; 
    //}

    int GetPerType(string _TpyeName)
    {
        return (int)System.Enum.Parse(typeof(ePERSONALITYTYPE), _TpyeName); //새로운방법
    }

}

// baseoffset 은 0일떄 네비게이션상 바닥에 붙어있다.
// stoping distance 는 공격 거리로 사용할수있따.
// bake 는 네비게이션 스태딕을 이용해 지형지물을 만든다. radius 는 0.3이하로 하지않는다 위험 엣지로부터의 규격 heigt 는 바닥에서부터의 높이
// mesh 는 기본적으로 덩어리 메시에대한 계산을 통해 최단거리를 찾을 수 있따.
// stpe height 는 높여버리면 안 먹을 수도 있다.
// 과제 목표치에 도달하면 idle로 돌아가게 만들어라.
// Off mesh links는 떨어져있는 메쉬들을 연결하는 방법,
// jump distance는 같은높이상의 연결되지 않은 메쉬를 건널수 있는 거리 만들때 가끔 거리가 에매해서 한쪾으로만 가능할때도 있다.
// 점프는 off mesh link라는 컴포넌트추가에서 있따.

