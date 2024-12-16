using DefineEnums;
using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class AIPlayer : AIBase
{
    // 플레이어 제어 관련
    [Header("제어 정보")]
    [SerializeField] float WalkSpeed = 2f;
    [SerializeField] float RunSpeed = 4.5f;
    [SerializeField] float JumpHeight = 3.0f;

    Rigidbody PlayerRD;
    float RotY = 60;
    float AttactDistance = 100;
    float CurrentSpeed = 1f;
    private Vector3 Movement;
    public int WeaponDamage;
    public bool IsJumping;
    public bool IsAttack { get; set; }
    public bool IsJump { get; set; }
    public bool IsRun { get; set; }

    //참조정보
    UIMiniInfoBox UiMiniInfoBox;
    WeaponManager WeaponManager;
    PhotonView PlayerPhotonView;
    //
    JoystickBase Joystick;
    //

    // 시간관련
    public bool IsReload { get; set; }
    float ReloadTime = 1f;
    int MaxBulletCount = 12;
    float PassReloadTime;
    int NowBulletCount;
    



    private void Start()
    {
        //Init();
        
        Joystick = Shared.SharedUIManager.Joystick;
    }

    void Update()
    {
        if (PlayerPhotonView.IsMine == false)
        {
            return;
        }

        if (PlayerObj.IsDead || Shared.IngameManager.CurrentState != eINGAMESTATE.eINGAMESTATE_PLAY)
        {
            return;
        }

        if (!Shared.SharedUIManager.IsPaused)
        {
            return;
        }

        
        //Shootting();
        float CameraY = Input.GetAxisRaw("Horizontal");
        transform.Rotate(0, RotY * CameraY * Time.deltaTime, 0);

        UpdateAI();
    }

    void FixedUpdate() // 이동은 FIxed가 더 좋다고함 회전은 업데이트
    {
        if (PlayerObj.IsDead || Shared.IngameManager.CurrentState != eINGAMESTATE.eINGAMESTATE_PLAY)
        {
            return;
        }

        if (!Shared.SharedUIManager.IsPaused)
        {
            return;
        }

        Move();
    }

    void Move()
    {
        //Vector2 moveInput = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")); // 이동 방향키 입력값 (수평 방향, 수직 방향)
        //IsWalk = (moveInput.magnitude != 0); // 이동 방향키 입력 판정 (0보다 크면 입력 발생)
        //if (Input.GetKey(KeyCode.LeftShift))
        //{
        //    IsRun = true;
        //}
        //else
        //{
        //    IsRun = false;
        //}
        //Debug.Log(Joystick.IsDragObj);


        AniController.SetBool("IsRun", IsRun); // 애니메이션 세팅
        CurrentSpeed = IsRun ? RunSpeed : WalkSpeed;
        float mz = (Input.GetAxisRaw("Vertical"));
        transform.Translate(Vector3.forward * mz * CurrentSpeed * Time.deltaTime);
        
        if (Joystick.IsDragObj)
        {
            Debug.Log(IsRun);
            PlayerObj.transform.Translate(new Vector3(Joystick.InputVector.x, 0, Joystick.InputVector.y) * Time.deltaTime * CurrentSpeed); // 테스트
        }

        if (Input.GetButton("Horizontal") || Input.GetButton("Vertical") || Joystick.InputVector.x != 0)
        {
            if (CurrentSpeed < 3)
            {
                ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_WALK);
            }
            else
            {
                ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_RUN);
            }
        }
    }

    void Jump()
    {
        if (!IsJumping)
        {
            IsJumping = true;
            PlayerRD.velocity = new Vector3(PlayerRD.velocity.x, JumpHeight, PlayerRD.velocity.z);
            AniController.SetTrigger("IsJump");
        }
    }

    public override void Init()
    {
        PlayerPhotonView = Shared.SharedIngameManager.PlayerPhotonViewObj;
        PlayerObj = Shared.SharedIngameManager.PlayerObj;
        AniController = GetComponentInChildren<Animator>();
        PlayerRD = GetComponentInChildren<Rigidbody>();
        UiMiniInfoBox = Shared.UIManager.Get<UIMiniInfoBox>(eINGAMEUINAME.eINGAMEUINAME_MINIINFOBOX);
        NowBulletCount = MaxBulletCount;
        Shared.SharedUIManager.IsPaused = true;
        PlayerObj.IsDead = false;
        IsJumping = false;
        IsAttack = true;
        IsRun = false;
        IsJump = false;

        WeaponManager = PlayerObj.PlayerWeaponManager;
        Debug.Log(WeaponManager);
        //
        WeaponManager.SetWeaponType(eWEAPONTYPE.eWEAPONTYPE_HANDGUN);
        WeaponDamage = WeaponManager.Att;
        //
        Debug.Log(object.ReferenceEquals(this, Shared.SharedIngameManager.AIPlayerObj));
        Debug.Log(PlayerObj.IsDead);

    }


    public override void UpdateAI() // 나중에 무기타입을 넣어볼 예정 // 이동하면서 공격같은걸 할려면 어떻게해야하지?? 찾아보니 애니메이션 블랜드를 사용해야하나? 그리고 효과적인 애니메이터 설정
    {
        if (PlayerObj.IsDead)
        {
            return;
        }
        else if (IsReload)
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_RELOAD);
            return;
        }

        base.UpdateAI();

        ConversionCondition();


    }

    protected override void Attack()
    {

        switch (WeaponManager.NowWeaPonType)
        {
            case eWEAPONTYPE.eWEAPONTYPE_HANDGUN:
                AniController.SetBool("IsGun", true);
                if (AniController.GetBool("IsSword") == true)
                {
                    AniController.SetBool("IsSword", false);
                }
                break;
            case eWEAPONTYPE.eWEAPONTYPE_SWORD:
                AniController.SetBool("IsSword", true);
                if (AniController.GetBool("IsGun") == true)
                {
                    AniController.SetBool("IsGun", false);
                }
                break;
        }
        

    }


    protected void ConversionCondition()
    {
        if (!Input.anyKey)
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_IDLE);
        }
        if ((Input.GetKeyDown(KeyCode.Space) || IsJump )&& !IsJumping)
        {
            Debug.Log(IsJump);
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_JUMP);
            Jump();
            IsJump = false;
        }
        if (/*Input.GetButtonDown("Fire1") ||*/ IsAttack)
        {
            Debug.Log(IsAttack);
            WeaponManager.WeaponAttack();
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_ATTACK);
            IsAttack = false;
        }

        //else if (Input.GetButton("Horizontal") || Input.GetButton("Vertical"))
        //{
        //    if (CurrentSpeed < 3)
        //    {
        //        ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_WALK);
        //    }
        //    else
        //    {
        //        ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_RUN);
        //    }
        //}
        
        //else if ()
        //{

        //}
    }


    //IEnumerator Reloadding()
    //{
    //    while (IsReload)
    //    {
    //        PassReloadTime += Time.deltaTime;
    //        if (PassReloadTime >= ReloadTime * Time.deltaTime)
    //        {
    //            PassReloadTime = 0;
    //            UiMiniInfoBox.SetAttackGauge(++NowBulletCount);
    //            if (NowBulletCount >= MaxBulletCount)
    //            {

    //                IsReload = false;
    //            }
    //        }
    //        yield return null;
    //    }
    //}
    //void Shootting()
    //{
    //    if (!IsReload)
    //    {
    //        if (Input.GetButtonDown("Fire1"))
    //        {
    //            if (!CastFireTouch(Input.mousePosition))
    //            {
    //                Debug.Log("아무것도 없다!!");
    //                return;
    //            }

    //            if (NowBulletCount-- > 0)
    //            {
    //                StopCoroutine(Reloadding());
    //                UiMiniInfoBox.SetAttackGauge(NowBulletCount);

    //            }
    //            else if (NowBulletCount <= 0)
    //            {
    //                IsReload = true;
    //                ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_RELOAD);
    //                StartCoroutine(Reloadding());
    //            }
    //        }
    //    }
    //}

    //bool CastFireTouch(Vector3 _TouchPos)
    //{
    //    RaycastHit rHit;
    //    Ray ray = PlayerObj.ActionCamaraObject.MyCam.ScreenPointToRay(_TouchPos);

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
    //                sensor.TouchTheSensor(PlayerObj.FinishedDamage, transform);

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
    //    Destroy(go, 2);
    //}

    public void Hitting(int _Damage)
    {
        int finalDam = _Damage - PlayerObj.FinishedDefence;
        finalDam = (finalDam <= 0) ? 1 : finalDam;
        PlayerObj.CharNowHP -= finalDam;
        if (PlayerObj.CharNowHP <= 0)
        {
            PlayerObj.CharNowHP = 0;
            PlayerObj.IsDead = true;
            //GetComponent<CapsuleCollider>().enabled = false;
            Debug.Log("YOU DIE");
        }
        UiMiniInfoBox.SetHpRate(PlayerObj.HpRate);
    }


    private void OnTriggerEnter(Collider _Other)
    {
        if (_Other.CompareTag("DamageZone"))
        {
            PlayerObj.ActionCamaraObject.StartHitShake(1);
            DamageDetectZone enemy = _Other.GetComponent<DamageDetectZone>();
            Hitting(enemy.MonsterFinishedDamage);
        }
    }

    private void OnCollisionEnter(Collision _Other) // 점프
    {
        if (_Other.gameObject.layer == LayerMask.NameToLayer("Map"))
        {
            IsJumping = false;
            //ChangeAniStateFromType(CurrentSpeed < 3 ? eANITYPECHAR.eANITYPECHAR_WALK : eANITYPECHAR.eANITYPECHAR_RUN);
        }
    }
}
