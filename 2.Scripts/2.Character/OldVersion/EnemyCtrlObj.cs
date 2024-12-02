//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using DefineEnums;
//using UnityEngine.AI;

//public class EnemyCtrlObj : CharBase
//{
//    [Header("제어 정보")]
//    [SerializeField] float _walkSpeed = 1f;
//    [SerializeField] float _runSpeed = 4.5f;
//    [SerializeField] float _maxWaitTime = 12f;
//    [SerializeField] float _minWaitTime = 4.2f;
//    [SerializeField] float _attackDistance = 1.5f;
//    //[SerializeField] float _speedScale = 1;
//    [Header("구성 정보")]
//    [SerializeField] Transform _rootZone;
//    [SerializeField] UIMainStatusWindow _uiMiniStatWnd;

//    // 참조
//    Animator _aniController; // 애니메이션을 하기 위해 스키니드 메쉬 랜더러가 필요하다.
//    NavMeshAgent _navAgent;  // 네비게이션의 제일 중요 요소는 맵 정보이다. 정확한 맵정보가 중요. 기본 맵 정보는 다음이 만들었다. // 네비게이션 오브젝트는 메쉬랜더러가 필요하다.
//    List<Vector3> _roammingList;
//    Transform _targetPlayer;
//    List<StrikeDetectSensor> _sensorList;
//    List<DamageDetectZone> _zoneList;
    

//    // 정보
//    PersonalityType _pType;
//    AniTypeChar _nowAniType;
//    RoammingType _myRoamType;
//    Vector3 _comebackPos;
//    bool _isHead;
//    int _waitSelectRate = 55;
//    int _nextIndex;
//    bool _isSelectAct;
//    float _nowWaitTime;
//    //float _movSpeed;
//    bool _IsReverse;
//    int _nextAttackID;

//    // 스텟
//    int _nowHP;
//    int _giveXp;

//    public override float _hpRate { get { return (float)_nowHP / _hp; } }
//    public override string _myName { get { return _name; } }
//    public override int _finishedDamage { get { return _att; } }  // 따루둔이유는 나중에 무기나 그런거장착하여 계산식을 리턴에 넣을 수 있기때문
//    public override int _finishedDefence { get { return _def; } }

//    void Update()
//    {
//        switch (_nowAniType)
//        {
//            case AniTypeChar.IDLE:
//                if ((_nowWaitTime -= Time.deltaTime) <= 0)
//                {
//                    _isSelectAct = false;
//                }
//                break;
//            case AniTypeChar.WALK:
//                if (_navAgent.remainingDistance <= _navAgent.stoppingDistance)  //remainingDistance 는 남은거리 stoppingDistance 는 멈추는거리 stoppingDistance = 0 
//                {
//                    _isSelectAct = false;
//                }
//                break;
//            case AniTypeChar.RUN:
//                if (_navAgent.remainingDistance <= _navAgent.stoppingDistance)  //remainingDistance 는 남은거리 stoppingDistance 는 멈추는거리 stoppingDistance = 0 
//                {
//                    ChangeAniStateFromType(AniTypeChar.ATTACK);
//                }
//                else
//                {
//                    _navAgent.SetDestination(_targetPlayer.position);
//                }
//                break;
//            case AniTypeChar.ATTACK:
//                if (_navAgent.remainingDistance <= _navAgent.stoppingDistance)
//                {
//                    transform.LookAt(_targetPlayer); // 밀려서 옆으로 빠질수도있으니깐 계속 플레이어방향을 보게한다.
//                }
//                else
//                {
//                    ChangeAniStateFromType(AniTypeChar.RUN);
//                    _navAgent.SetDestination(_targetPlayer.position);
//                }
//                break;

//        }

//        //if (Vector3.Distance(transform.position, _roammingList[_nextIndex]) <= (_navAgent.speed * Time.deltaTime)) 이게 전에 배운거
       

//        ProcessAISelect();
//    }

//    public void InitSetData(int charindex, int startIdx, List<Vector3> points, RoammingType type)
//    {
//        _aniController = GetComponent<Animator>();
//        _navAgent = GetComponent<NavMeshAgent>();
//        string name = GameTableManager._instance.Get(TableName.CharacterInfoTable).ToS(charindex, CharacterInfoTable.Index.CharName.ToString());  // 테이블에서 이름을 가져오는것

//        int att = GameTableManager._instance.Get(TableName.CharacterInfoTable).ToI(charindex, CharacterInfoTable.Index.Att.ToString());

//        int def = GameTableManager._instance.Get(TableName.CharacterInfoTable).ToI(charindex, CharacterInfoTable.Index.Def.ToString());

//        int hp = GameTableManager._instance.Get(TableName.CharacterInfoTable).ToI(charindex, CharacterInfoTable.Index.HP.ToString());

//        base.InitializeDate(name, att, def, hp);
//        _nowHP = hp;

//        _giveXp = GameTableManager._instance.Get(TableName.CharacterInfoTable).ToI(charindex, CharacterInfoTable.Index.Exp.ToString());
        
//        _roammingList = points;
//        string personality = GameTableManager._instance.Get(TableName.CharacterInfoTable).ToS(charindex, CharacterInfoTable.Index.Personality.ToString()); //테이블에서 타입을 가져오는것

//        _myRoamType = type;
//        _waitSelectRate = GetPerType(personality);
//        _nextIndex = startIdx;

//        _sensorList = new List<StrikeDetectSensor>();
//        StrikeDetectSensor[] sensor = gameObject.GetComponentsInChildren<StrikeDetectSensor>(); // 여러개의 컴포넌트를 저장하고 컴포넌트를 주입하는법
//        foreach (StrikeDetectSensor sds in sensor)
//        {
//            sds.InitSet(this);
//            _sensorList.Add(sds);
//        }
//        _zoneList = new List<DamageDetectZone>();
//        for (int n = 0; n < _rootZone.childCount; n++)
//        {
//            DamageDetectZone zone = _rootZone.GetChild(n).GetComponent<DamageDetectZone>();
//            zone.IniteSet(this);
//            zone.ZoneOnOff(false);
//            _zoneList.Add(zone);
//        }

//        _uiMiniStatWnd.InitData(_name);
//        _uiMiniStatWnd.WindowVisible(false);
//    }

//    public void SetPosition(Vector3 pos)
//    {
//        _navAgent.SetDestination(pos);
//        //SetSpeedScale(_speedScale);
//        ChangeAniStateFromType(AniTypeChar.WALK);
//    }

//    public void Hitting(HitPosType hitpos, int Damage, Transform target)
//    {
//        int finalDam = Damage;
//        if (_targetPlayer == null)
//        {
//            _targetPlayer = target;
//        }
//        if (hitpos == HitPosType.HEAD)
//        {
//            // 원샷에 해당하는 내용
//            finalDam += DefineUtility._criticalMagnificaiton;
//            _targetPlayer.GetComponent<Player>().TakeXp(_giveXp);
//        }
//        _nowHP -= ((finalDam -= _finishedDamage) < 0) ? 1 : finalDam;
        
//        if (_nowHP <= 0)
//        {
//            _nowHP = 0;
//            _uiMiniStatWnd.SetRate(_hpRate);
//            ChangeAniStateFromType(AniTypeChar.DEATH);
//            for (int n = 0; n < _sensorList.Count; n++)
//            {
//                _sensorList[n].DisableTrigger();
//            }
//            Destroy(gameObject, DefineUtility._timeDisapperBody);
//            _targetPlayer.GetComponent<Player>().TakeXp(_giveXp);
//            IngameManager._instance.AddKill();
//            return;
//        }
//        _uiMiniStatWnd.SetRate(_hpRate); // 맞을때 hp가 보이게하는 것
        
//        if (Vector3.Distance(_targetPlayer.position, transform.position) <= _attackDistance)
//        {
//            // 공격 시작하는 내용
//            ChangeAniStateFromType(AniTypeChar.ATTACK);
//        }
//        else
//        {
//            ChangeAniStateFromType(AniTypeChar.RUN);// 플레이어에게 이동하는 내용
//            _navAgent.SetDestination(_targetPlayer.position);                                       // 링크 주변과 이어져 상호작용하는게 있다.ex 주변적도 같이 공격하는 등
//        }
//        //Debug.Log(hispos);
//    }

//    void SetSpeedScale(float scale)
//    {
//        _navAgent.speed = _walkSpeed * scale;
//        _aniController.speed = _walkSpeed * scale;
//    }

//    public void StartAttack(int id)
//    {
//        _zoneList[id].ZoneOnOff(true);
//    }

//    public void EndAttack(int id)
//    {
//        _zoneList[id].ZoneOnOff(false);
//        _nextAttackID = Random.Range(0, _zoneList.Count);
//        _aniController.SetInteger("AttackID", _nextAttackID);
//    }

//    Vector3 GetNextPosition()  // 여기서 로밍포인트를 해야한다.
//    {
//		int index = -1;
//		switch (_myRoamType)
//		{
//			case RoammingType.RandomIndex:
				
//				do
//				{
//					index = Random.Range(0, _roammingList.Count);

//				} while (index == _nextIndex);
//				_nextIndex = index;
//				break;
//			case RoammingType.InOrderRoop:
//				if (++_nextIndex >= _roammingList.Count)
//				{
//					_nextIndex = 0;
//				}
//				break;
//			case RoammingType.InOrderOne:
//                if (++_nextIndex >= _roammingList.Count)
//                {
//                    _waitSelectRate = 100;
//                    _nextIndex = _roammingList.Count - 1;
//                    //return _roammingList[0]; 내가 한것
//                }
//                break;
//			case RoammingType.BackNForth:  // 끝까지 갔다가 끝에서 처음으로 돌아왔다가 하는것을 만들어야함
                
//                {
//                    //int srt = 0;
//                    //int last = 1;
//                    //if (_nextIndex == srt)
//                    //{
//                    //    _nextIndex = last;
//                    //}
//                    //else
//                    //{
//                    //    _nextIndex = srt;
//                    //}
//                } // 내가한것
//                if (_IsReverse)
//                {
//                    if(--_nextIndex < 0)
//                    {
//                        _nextIndex = 1;
//                        _IsReverse = false;
//                    }
//                }
//                else
//                {
//                    if (++_nextIndex >= _roammingList.Count)
//                    {
//                        _nextIndex = _roammingList.Count - 2;
//                        _IsReverse = true;
//                    }
//                }
//				break;
//		}

//        return _roammingList[_nextIndex];
        
//    }

//    void ProcessAISelect()
//    {
//        if (!_isSelectAct)
//        {
//            int number = Random.Range(0,100); // 정수는 이상 미만
//            if (number < _waitSelectRate)
//            {
//                //대기
//                _nowWaitTime = Random.Range(_minWaitTime, _maxWaitTime); // 실수일경우 이상 이하
//                ChangeAniStateFromType(AniTypeChar.IDLE);
//                //Debug.LogFormat("IDLE({0})초", _nowAniType);
//            }
//            else
//            {
//                 _navAgent.destination = GetNextPosition(); //이동
//                ChangeAniStateFromType(AniTypeChar.WALK);
//            }
//            _isSelectAct = true;
//        }
//    }    

//    public void ChangeAniStateFromType(AniTypeChar type)
//    {
//        if (_isDead)
//        {
//            return;
//        }

//        switch (type)
//        {
//            case AniTypeChar.IDLE:
//                _aniController.SetInteger("IdleID", Random.Range(0,2)); // 나중에 수정해야함
//                break;
//            case AniTypeChar.WALK:
//                _navAgent.speed = _walkSpeed;
//                _navAgent.stoppingDistance = 0;
//                break;
//            case AniTypeChar.RUN:
//                _navAgent.speed = _runSpeed;
//                _navAgent.stoppingDistance = _attackDistance;
//                break;
//            case AniTypeChar.ATTACK:
//                _aniController.SetInteger("AttackID", 1);
//                break;

//            case AniTypeChar.DEATH:
//                _aniController.SetTrigger("DeadAct");
//                _aniController.SetBool("IsHDead", _isHead);
//                _navAgent.enabled = false;
//                break;
//        }
//        _aniController.SetInteger("AniState", (int)type);

//        _nowAniType = type;
//    }
    
//    int GetPerType(string tpyeName)
//    {
//        {
//            //int rate = 0;
//            //switch (tpye)
//            //{
//            //    case "Excited":
//            //        rate = (int)PersonalityType.Excited;
//            //        break;
//            //    case "Impatient":
//            //        rate = (int)PersonalityType.Impatient;
//            //        break;
//            //    case "Ordinary":
//            //        rate = (int)PersonalityType.Ordinary;
//            //        break;
//            //    case "Relaxed":
//            //        rate = (int)PersonalityType.Relaxed;
//            //        break;
//            //    case "Lazy":
//            //        rate = (int)PersonalityType.Lazy;
//            //        break;

//            //}
//            //return rate;
//        } // 내가한 방법
//        return (int)System.Enum.Parse(typeof(PersonalityType), tpyeName); //새로운방법
//    }    
    
//}

//// baseoffset 은 0일떄 네비게이션상 바닥에 붙어있다.
//// stoping distance 는 공격 거리로 사용할수있따.
//// bake 는 네비게이션 스태딕을 이용해 지형지물을 만든다. radius 는 0.3이하로 하지않는다 위험 엣지로부터의 규격 heigt 는 바닥에서부터의 높이
//// mesh 는 기본적으로 덩어리 메시에대한 계산을 통해 최단거리를 찾을 수 있따.
//// stpe height 는 높여버리면 안 먹을 수도 있다.
//// 과제 목표치에 도달하면 idle로 돌아가게 만들어라.
//// Off mesh links는 떨어져있는 메쉬들을 연결하는 방법,
//// jump distance는 같은높이상의 연결되지 않은 메쉬를 건널수 있는 거리 만들때 가끔 거리가 에매해서 한쪾으로만 가능할때도 있다.
//// 점프는 off mesh link라는 컴포넌트추가에서 있따.

