using DefineEnums;
using Photon.Pun;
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

    public void SetNickname(string _name)
    {
        Name = _name; // 추후 칭호나 길드명 같은 게 생겨도 여기서 처리하면 
    }

    int Level;
    int NowXp;
    int NextXp;
    int PreXp;
    int Nowlevel;
    float AttactDistance = 100;

    [Header("제어 정보")]
    

    UIMiniInfoBox UiMiniInfoBox;
    UIPaused UIPaused;
    ActionCamaraObj ActCam;
    WeaponManager WeaponManagerObj;
    AIPlayer AIPlayerObj;
    PhotonView PlayerPhotonView;

    // 무기관련
    int MaxBulletCount = 12;
    float ReloadTime = 3f;
    float PassReloadTime;
    int NowBulletCount;
    bool IsReload;
    bool IsEnd;

    public ActionCamaraObj ActionCamaraObject { get { return ActCam; } set { ActCam = value; } }
    public override float HpRate { get { return (float)NowHP / Hp; } }
    public override string MyName { get { return Name; } }
    public override int FinishedDamage { get { return Atk + AIPlayerObj.WeaponDamage; } }
    public override int FinishedDefence { get { return Def; } }

    public override int CharNowHP  { get { return NowHP; } set {NowHP = value; } }

    public float XpRate { get { return (float)NowXp / (NextXp/* - PreXp*/); } }
    public bool IsManualCameraControl = false;


    void Start() 
    {
        
    }

    public void InitSetData(string _Name, int _Level, UIMiniInfoBox _InfoBox)
    {
        Level = _Level;

        int att = Shared.SharedTableManager.LevelUp.Get(_Level).AttPow;
        int def = Shared.SharedTableManager.LevelUp.Get(_Level).DefPow;
        NowHP = Shared.SharedTableManager.LevelUp.Get(_Level).HP; ;
        PreXp = Shared.SharedTableManager.LevelUp.Get(_Level).Exp;
        NextXp = Shared.SharedTableManager.LevelUp.Get(_Level + 1).Exp;

        InitStart(_Name, att, def, NowHP);
        //
        WeaponManagerObj = Shared.SharedIngameManager.PlayerWeaponManager;
        AIPlayerObj = Shared.SharedIngameManager.AIPlayerObj;
        //
        ActCam = Camera.main.GetComponent<ActionCamaraObj>();

        UiMiniInfoBox = _InfoBox;
        UiMiniInfoBox.OpenBox(this);

        NowBulletCount = MaxBulletCount;
        PassReloadTime = 0;
        IsDead = false;
        IsReload = false;
        IsEnd = false;
    }

    public void TakeXp(int _Xp)
    {
        NowXp += _Xp;
        if (NowXp >= NextXp)
        {
            // 레벨업
            UIMiniInfoBox box = Shared.UIManager.Get<UIMiniInfoBox>(eINGAMEUINAME.eINGAMEUINAME_MINIINFOBOX);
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
    
    public void SetLevelUp(int _Level, UIMiniInfoBox _InfoBox)
    {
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

    public void SetWeaponDamage()
    {
        if (UiMiniInfoBox != null)  // UI 업데이트
        {
            UiMiniInfoBox.OpenBox(this);
        }
    }

    public void ApplyConsumptionEffect(int _RestoreHP, int _IncreaseMaxHP, int _AttackPower, int _Defense)
    {
        if (_RestoreHP > 0)  // HP 회복
        {
            NowHP += _RestoreHP;
            if (NowHP > Hp)
                NowHP = Hp;
        }

        if (_IncreaseMaxHP > 0) // 최대 체력 증가
        {
            Hp += _IncreaseMaxHP;
            NowHP += _IncreaseMaxHP; // 최대체력 증가시 현재체력도 같이 증가
        }


        if (_AttackPower > 0) // 공격력 증가
        {
            Atk += _AttackPower;
        }

        if (_Defense > 0) // 방어력 증가
        {
            Def += _Defense;
        }
        Debug.Log("_RestoreHP" + _RestoreHP + "\nNowHP" + NowHP + "\n_IncreaseMaxHP" + _IncreaseMaxHP + "\nHp" + Hp + "\n_AttackPower" + _AttackPower + "\nAtk" + Atk + "\n_Defense" + _Defense + "\nDef" + Def);
        if (UiMiniInfoBox != null)  // UI 업데이트
        {
            UiMiniInfoBox.OpenBox(this);
        }
    }

    public string GetATTValue() { return Atk.ToString(); }

    public string GetDEFValue() { return Def.ToString(); }

    public string GetRangeValue() 
    {
        return Shared.SharedTableManager.WeaponItemInfo.Get((int)(Shared.SharedIngameManager.PlayerWeaponManager.NowWeaPonType)).AttRange.ToString(); 
    }

    public string GetHPValue() { return Hp.ToString(); }

    public string GetLevle() { return Level.ToString(); }

    public string GetNowExp() { return NowXp.ToString(); }

    public string GetTotalExp() { return NextXp.ToString(); }

}
