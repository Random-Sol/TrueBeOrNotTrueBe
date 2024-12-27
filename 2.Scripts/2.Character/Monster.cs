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
    public eMONSTERTYPE MonsterType { get; set; }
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
    }

    public void InitSetData(int _Charindex, int _StartIdx, List<Vector3> _Points, eROAMMINGTYPE _Type)
    {
        AIMonsterObj = GetComponent<AIMonster>();        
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

        UiMiniStatWnd.InitData(name);
        Debug.Log(UiMiniStatWnd);
        Debug.Log(name);
        UiMiniStatWnd.WindowVisible(false);
        IsDead = false;
    }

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

