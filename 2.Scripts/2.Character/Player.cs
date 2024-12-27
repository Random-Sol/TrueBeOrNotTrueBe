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

    int Level;
    int NowXp;
    int NextXp;
    int PreXp;
    int Nowlevel;
    float AttactDistance = 100;

    [Header("제어 정보")]
    [SerializeField] float WalkSpeed = 1f;
    [SerializeField] float RunSpeed = 4.5f;

    UIMiniInfoBox UiMiniInfoBox;
    UIPaused UIPaused;
    ActionCamaraObj ActCam;
    WeaponManager WeaponManagerObj;
    AIPlayer AIPlayerObj;
    PhotonView PlayerPhotonView;

    // 무기관련
    float ReloadTime = 3f;
    int MaxBulletCount = 12;
    float PassReloadTime;
    int NowBulletCount;
    bool IsReload;
    bool IsEnd;

    public ActionCamaraObj ActionCamaraObject { get { return ActCam; } set { ActCam = value; } }
    public WeaponManager PlayerWeaponManager { get { return WeaponManagerObj; } }
    public override float HpRate { get { return (float)NowHP / Hp; } }
    public override string MyName { get { return Name; } }
    public override int FinishedDamage { get { return Atk + AIPlayerObj.WeaponDamage; } }
    public override int FinishedDefence { get { return Def; } }

    public override int CharNowHP  { get { return NowHP; } set {NowHP = value; } }

    public float XpRate { get { return (float)NowXp / (NextXp - PreXp); } }
    public bool IsManualCameraControl = false;

    void Start() // fixed로 바꾸면 클릭했을때 입력이 6번씩됨 왜?
    {
        //PlayerPhotonView = Shared.SharedIngameManager.PlayerPhotonViewObj;

        //if (PlayerPhotonView.IsMine == true)
        //{
        //    ActCam.gameObject.SetActive(true); // 이거 안하면 카메라가 여러개 인식되서 화면이 이상해짐 그래서 꺼두고 다시 켜야한다.
        //}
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
        WeaponManagerObj = new WeaponManager();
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
        Atk += WeaponManagerObj.Att;
    }
}

