using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class Player : CharacterBase
{


    public void InitStart(string _Name, int _Atk, int _Def, int _Hp)
    {
        Name = _Name;
        Hp = _Hp;
        Atk = _Atk;
        Def = _Def;
    }

    int Level;
    int NowXp;
    int NextXp;
    int PreXp;
    int Nowlevel;
    float AttactDistance = 100;

    [Header("제어 정보")]
    [SerializeField] float WalkSpeed = 1f;
    [SerializeField] float RunSpeed = 4.5f;

    eANITYPECHAR NowAniType;
    UIMiniInfoBox UiMiniInfoBox;
    List<Transform> MovementPointList;
    UIPaused UIPaused;
    ActionCamaraObj ActCam;


    // 무기관련
    float ReloadTime = 3f;
    int MaxBulletCount = 12;
    float PassReloadTime;
    int NowBulletCount;
    bool IsReload;
    bool IsEnd;

    public ActionCamaraObj ActionCamaraObject { get { return ActCam; } set { ActCam = value; } }

    public override float HpRate { get { return (float)NowHP / Hp; } }
    public override string MyName { get { return Name; } }
    public override int FinishedDamage { get { return Atk; } }
    public override int FinishedDefence { get { return Def; } }

    public override int CharNowHP  { get { return NowHP; } set {NowHP = value; } }

    public float XpRate { get { return (float)NowXp / (NextXp - PreXp); } }

    void Update() // fixed로 바꾸면 클릭했을때 입력이 6번씩됨 왜?
    {
        //if (IsDead || Shared.IngameManager.CurrentState != eINGAMESTATE.eINGAMESTATE_PLAY)
        //{
        //    return;
        //}

        //if (!Shared.SharedUIManager.IsPaused)
        //{
        //    return;
        //}

        //if (!IsReload)
        //{
        //    if (Input.GetButtonDown("Fire1"))
        //    {
        //        if (!CastFireTouch(Input.mousePosition))
        //        {
        //            Debug.Log("아무것도 없다!!");
        //            return;
        //        }

        //        if (NowBulletCount-- > 0)
        //        {
        //            StopCoroutine(Reload());
        //            UiMiniInfoBox.SetAttackGauge(NowBulletCount);

        //        }
        //        else
        //        {
        //            IsReload = true;
        //            StartCoroutine(Reload());
        //        }
        //    }
        //}
        //float CameraY = Input.GetAxisRaw("Horizontal");
        //float mz = Input.GetAxisRaw("Vertical");
        //transform.Translate(Vector3.forward * mz *  Time.deltaTime);
        //transform.Rotate(0, RotY * CameraY * Time.deltaTime, 0);
    }


    public void TakeXp(int _Xp)
    {
        NowXp += _Xp;
        if (NowXp >= NextXp)
        {
            // 레벨업
            UIMiniInfoBox box = Shared.UIManager.Get<UIMiniInfoBox>(InGameUIName.MiniInfoBox);
            SetLevelUp(++Nowlevel, box);
            if (UiMiniInfoBox != null)
            {
                UiMiniInfoBox.OpenBox(this);
            }
        }
        else
        {
            if (UiMiniInfoBox != null)
            {
                UiMiniInfoBox.SetXpRate(XpRate);

            }
        }
    }

    public void InitSetData(string _Name, int _Level, List<Transform> _List, UIMiniInfoBox _InfoBox)
    {

        //TableBase tb = Shared.SharedGameTableManager.Get(TableName.LevelUPInfoTable);
        //int att = tb.ToI(_Level, LevelUpTable.Index.AttPow.ToString());
        //int def = tb.ToI(_Level, LevelUpTable.Index.DefPow.ToString());
        //NowHP = tb.ToI(_Level, LevelUpTable.Index.HP.ToString()); ;
        //PreXp = tb.ToI(_Level, LevelUpTable.Index.Exp.ToString());
        //NextXp = tb.ToI(_Level + 1, LevelUpTable.Index.Exp.ToString());
        Level = _Level;

        int att = Shared.SharedTableManager.LevelUp.Get(_Level).AttPow;
        int def = Shared.SharedTableManager.LevelUp.Get(_Level).DefPow;
        NowHP = Shared.SharedTableManager.LevelUp.Get(_Level).HP; ;
        PreXp = Shared.SharedTableManager.LevelUp.Get(_Level).Exp;
        NextXp = Shared.SharedTableManager.LevelUp.Get(_Level + 1).Exp;

        InitStart(_Name, att, def, NowHP);
        
        ActCam = Camera.main.GetComponent<ActionCamaraObj>();

        UiMiniInfoBox = _InfoBox;
        UiMiniInfoBox.OpenBox(this);

        NowBulletCount = MaxBulletCount;
        PassReloadTime = 0;
        IsDead = false;
        IsReload = false;
        IsEnd = false;

        //Shared.SharedUIManager.IsPaused = false;

        MovementPointList = _List;


    }


    public void SetLevelUp(int _Level, UIMiniInfoBox _InfoBox)
    {
        //TableBase tb = Shared.SharedGameTableManager.Get(TableName.LevelUPInfoTable);

        //int att = tb.ToI(_Level, LevelUpTable.Index.AttPow.ToString());
        //int def = tb.ToI(_Level, LevelUpTable.Index.DefPow.ToString());
        //NowHP = tb.ToI(_Level, LevelUpTable.Index.HP.ToString());
        //PreXp = tb.ToI(_Level, LevelUpTable.Index.Exp.ToString());
        //NextXp = tb.ToI(_Level + 1, LevelUpTable.Index.Exp.ToString());
        Level = _Level;

        int att = Shared.SharedTableManager.LevelUp.Get(_Level).AttPow;
        int def = Shared.SharedTableManager.LevelUp.Get(_Level).DefPow;
        NowHP = Shared.SharedTableManager.LevelUp.Get(_Level).HP; ;
        PreXp = Shared.SharedTableManager.LevelUp.Get(_Level).Exp;
        NextXp = Shared.SharedTableManager.LevelUp.Get(_Level + 1).Exp;

        InitStart(Name, att, def, NowHP);

        UiMiniInfoBox = _InfoBox;
        UiMiniInfoBox.OpenBox(this);
    }

    public void StatMovement()
    {
        StartCoroutine(BetweenPhaseMovemet());
    }

    IEnumerator BetweenPhaseMovemet()
    {


        Shared.IngameManager.PlayGame();
        yield return null;
    }

    //IEnumerator Reload()
    //{
    //    WaitForSeconds deltaTime = new WaitForSeconds(Time.deltaTime);
    //    while (IsReload)
    //    {
    //        PassReloadTime += Time.deltaTime;
    //        if (PassReloadTime >= ReloadTime * Time.deltaTime)
    //        {
    //            PassReloadTime = 0;
    //            UiMiniInfoBox.SetAttackGauge(++NowBulletCount);
    //            if (NowBulletCount == MaxBulletCount)
    //            {
    //                IsReload = false;
    //            }
    //        }
    //        yield return deltaTime;
    //    }
    //}
    //bool CastFireTouch(Vector3 _TouchPos)
    //{
    //    RaycastHit rHit;
    //    Ray ray = ActCam.MyCam.ScreenPointToRay(_TouchPos);

    //    int lMask = 1 << LayerMask.NameToLayer("Enemy");
    //    lMask |= 1 << LayerMask.NameToLayer("Map");
    //    if (Physics.Raycast(ray, out rHit, AttactDistance, lMask))
    //    {
    //        switch (rHit.transform.tag)
    //        {
    //            case "Terrain":
    //                //Debug.Log("Map에 맞았습니다..");
    //                StartEffect(rHit.point, EffectType.MapHit);
    //                break;
    //            case "Topographical":
    //                //Debug.Log("지형 오브젝트에 닿았습니다..");
    //                StartEffect(rHit.point, EffectType.TerrainTopographical);
    //                break;
    //            case "EnHead":
    //            case "EnBody":
    //                Debug.Log(rHit.transform.tag);
    //                StartEffect(rHit.point, EffectType.EnemyHit);
    //                StrikeDetectSensor sensor = rHit.transform.GetComponent<StrikeDetectSensor>();
    //                sensor.TouchTheSensor(FinishedDamage, transform);

    //                break;
    //            default:
    //                Debug.Log(rHit.transform.name + "의 Tag가 이상합니다. 확인바랍니다.");
    //                break;
    //        }
    //        return true;
    //    }

        
    //    return false;
    //}

    //void StartEffect(Vector3 _Point, EffectType _Type)
    //{
    //    GameObject prefab = Shared.ResPoolManager.GetEffPrefab(_Type);
    //    GameObject go = Instantiate(prefab, _Point, Quaternion.identity);
    //    Destroy(go, 4);
    //}

    //void Hitting(int _Damage)
    //{
    //    int finalDam = _Damage - FinishedDefence;
    //    finalDam = (finalDam <= 0) ? 1 : finalDam;
    //    NowHP -= finalDam;
    //    if (NowHP <= 0)
    //    {
    //        NowHP = 0;
    //        IsDead = true;
    //        GetComponent<CapsuleCollider>().enabled = false;
    //        Debug.Log("YOU DIE");
    //    }
    //    UiMiniInfoBox.SetHpRate(HpRate);
    //}


    //void OnTriggerEnter(Collider _Other)
    //{
    //    if (_Other.CompareTag("DamageZone"))
    //    {
    //        ActCam.StartHitShake(1);
    //        Debug.Log("맞았음");
    //        DamageDetectZone enemy = _Other.GetComponent<DamageDetectZone>();
    //        AI.Hitting(enemy._finishedDamage);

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
    //            break;
    //        case eANITYPECHAR.eANITYPECHAR_WALK:
    //            NavAgent.speed = WalkSpeed;
    //            NavAgent.stoppingDistance = 0;
    //            break;
    //        case eANITYPECHAR.eANITYPECHAR_ATTACK:

    //            break;
    //        case eANITYPECHAR.eANITYPECHAR_RELOAD:
    //            break;
    //    }
    //    AniController.SetInteger("AniState", (int)_Type);

    //    NowAniType = _Type;
    //}
}

