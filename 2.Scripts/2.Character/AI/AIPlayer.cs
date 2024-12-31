using DefineEnums;
using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class AIPlayer : AIBase, IPunObservable
{
    // 플레이어 제어 관련
    [Header("제어 정보")]
    [SerializeField] float WalkSpeed = 2f;
    [SerializeField] float RunSpeed = 4.5f;
    [SerializeField] float JumpHeight = 3.0f;

    Rigidbody PlayerRD;
    float RotY = 60;
    float CurrentSpeed = 1f;
    float yRotation;
    float xRotation;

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
    Text NickName;
    UICameraRot UICameraRotObj;
    //
    float combatRange ; // 전투 시작 거리
    float combatExitTime = 5f; // 전투 종료까지의 시간
    bool IsInCombat = false;
    float lastCombatTime;
    // 
    public bool IsReload { get; set; }
    float ReloadTime = 1f;
    int MaxBulletCount = 12;
    float PassReloadTime;
    int NowBulletCount;




    private void Start()
    {
        //Init();

        Joystick = Shared.SharedUIManager.Joystick;
        PlayerPhotonView = gameObject.GetComponent<PhotonView>();
        PlayerObj = Shared.SharedIngameManager.PlayerObj;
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
        CheckCombatStatus();
        UpdateAI();
    }

    void FixedUpdate() // 이동은 FIxed가 더 좋다고함 회전은 업데이트
    {
        if (PlayerPhotonView.IsMine == false) {
            return;
        }

        if (PlayerObj.IsDead || Shared.IngameManager.CurrentState != eINGAMESTATE.eINGAMESTATE_PLAY) {
            return;
        }

        if (!Shared.SharedUIManager.IsPaused) {
            return;
        }

        if (!PlayerObj.IsManualCameraControl) {
            UICameraRotObj.CamPivot.rotation = Quaternion.Slerp(UICameraRotObj.CamPivot.rotation, UICameraRotObj.TargetRotation, 3 * Time.deltaTime);
        }
        Move();
    }

    void Move()
    {
        AniController.SetBool("IsRun", IsRun); // 애니메이션 세팅
        CurrentSpeed = IsRun ? RunSpeed : WalkSpeed;
        float mz = (Input.GetAxisRaw("Vertical"));
        transform.Translate(Vector3.forward * mz * CurrentSpeed * Time.deltaTime);

        //Vector3 dir = new Vector3(Joystick.InputVector.x, 0, Joystick.InputVector.y); // new Vector3(h, 0, v)가 자주 쓰이게 되었으므로 dir이라는 변수에 넣고 향후 편하게 사용할 수 있게 함
        float horizontal = Joystick.InputVector.x;
        float vertical = Joystick.InputVector.y;

        Vector3 movement = (PlayerObj.ActionCamaraObject.transform.right * horizontal + PlayerObj.ActionCamaraObject.transform.forward * vertical).normalized;
        movement.y = 0f;


        if (Joystick.IsDragObj)
        {
            
            //Vector3 MovePosition = new Vector3( Joystick.InputVector.x , 0, Joystick.InputVector.y);
            //new Vector3(-Joystick.InputVector.y * CurrentSpeed * Time.fixedDeltaTime, 0, Joystick.InputVector.x * CurrentSpeed * Time.fixedDeltaTime);
            //MovePosition = transform.TransformDirection(MovePosition); // 로컬 좌표계의 이동 방향을 월드 좌표계로 변환
            transform.position += (movement * CurrentSpeed * Time.fixedDeltaTime); // 테스트
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, CurrentSpeed * Time.deltaTime);            
        }
        if (Input.GetButton("Horizontal") || Input.GetButton("Vertical") || movement.magnitude != 0)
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

    //void Rotate()
    //{
    //    float mouseX = Input.GetAxisRaw("Mouse X") * CurrentSpeed * Time.deltaTime;
    //    float mouseY = Input.GetAxisRaw("Mouse Y") * CurrentSpeed * Time.deltaTime;

    //    yRotation += mouseX;    // 마우스 X축 입력에 따라 수평 회전 값을 조정
    //    xRotation -= mouseY;    // 마우스 Y축 입력에 따라 수직 회전 값을 조정

    //    xRotation = Mathf.Clamp(xRotation, -90f, 90f);  // 수직 회전 값을 -90도에서 90도 사이로 제한

    //    //PlayerObj.ActionCamaraObject.transform.rotation = Quaternion.Euler(xRotation, yRotation, 0); // 카메라의 회전을 조절
    //    transform.rotation = Quaternion.Euler(0, yRotation, 0);             // 플레이어 캐릭터의 회전을 조절
    //}   

    void Jump()
    {
        if (!IsJumping)
        {
            IsJumping = true;
            PlayerRD.velocity = new Vector3(PlayerRD.velocity.x, JumpHeight, PlayerRD.velocity.z);
            AniController.SetTrigger("IsJump");
        }
    }

    void GetItem()
    {
        if (gameObject.tag == "Weapon")
        {

        }
    }

    public bool CastFireTouchObject(Vector3 _TouchPos)
    {
        RaycastHit rHit;
        Ray ray = PlayerObj.ActionCamaraObject.MyCam.ScreenPointToRay(_TouchPos);

        int lMask = 1 << LayerMask.NameToLayer("Item");
        if (Physics.Raycast(ray, out rHit, 100, lMask))
        {
            switch (rHit.transform.tag)
            {
                case "Weapon":
                    // 여기에 아이템 테두리에 초록색으로 띄우게 하는거 하면 좋을듯? 아니면 그냥 일정거리 안에들어가는 웨폰이나 물약오브젝트에 테투리같은거 씌우는걸 만들어야할듯
                    break;
            }
            return true;
        }
        return false;
    }

    public override void Init()
    {
        //
        PlayerPhotonView = Shared.SharedIngameManager.PlayerPhotonViewObj;
        NickName = GameObject.Find("NickNameText").GetComponent<Text>();
        NickName.text = PlayerPhotonView.Owner.NickName;
        UICameraRotObj = GameObject.Find("CamRotator").GetComponent<UICameraRot>();

        //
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
        //
        WeaponManager.SetWeaponType(eWEAPONTYPE.eWEAPONTYPE_SWORD);
        WeaponDamage = WeaponManager.Att;
        combatRange = (WeaponManager.NowWeaPonType == eWEAPONTYPE.eWEAPONTYPE_SWORD) ? 3 : 10;
        //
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
        NickName.transform.rotation = Shared.IngameManager.PlayerObj.ActionCamaraObject.transform.rotation;
        //NickName.transform.LookAt((Shared.IngameManager.PlayerObj.ActionCamaraObject.transform.position));
        base.UpdateAI();
        //
        if (IsInCombat)
        {
            GameObject nearestEnemy = FindNearestEnemy();
            if (nearestEnemy != null)
            {
                Vector3 targetDirection = nearestEnemy.transform.position - transform.position;
                targetDirection.y = 0; // Y축 회전 방지
                Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5f * Time.deltaTime);
            }
        }
        //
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
    protected override void Death()
    {
        AniController.SetBool("IsDead", true);
        PlayerObj.IsDead = true;
    }


    protected void ConversionCondition()
    {
        if (!Input.anyKey)
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_IDLE);
        }
        if ((Input.GetKeyDown(KeyCode.Space) || IsJump) && !IsJumping)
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

    }

    public void GetDamage(int _Damage)
    {
        int finalDam = _Damage - PlayerObj.FinishedDefence;
        finalDam = (finalDam <= 0) ? 1 : finalDam;
        PlayerObj.CharNowHP -= finalDam;
        if (PlayerObj.CharNowHP <= 0)
        {
            PlayerObj.CharNowHP = 0;
            //GetComponent<CapsuleCollider>().enabled = false;
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_DEATH);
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
            GetDamage(enemy.MonsterFinishedDamage);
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

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            // 내가 이 플레이어 소유자라면, 다른 이에게 우리 정보 보냄
            stream.SendNext(transform.position);
            stream.SendNext(transform.rotation);
        }
        else
        {
            // 아니라면, 정보를 받음.
            transform.position = (Vector3)stream.ReceiveNext();
            transform.rotation = (Quaternion)stream.ReceiveNext();
        }
    }
    private GameObject FindNearestEnemy() // 가까운 적찾기
    {
        GameObject nearest = null;
        float minDistance = Mathf.Infinity;
        Vector3 currentPosition = transform.position;

        int enemyLayerMask = 1 << LayerMask.NameToLayer("Enemy"); // "Enemy" 레이어의 마스크 생성
        Collider[] enemyColliders = Physics.OverlapSphere(currentPosition, 100f, enemyLayerMask);    // 특정 반경 내의 모든 콜라이더 찾기

        foreach (Collider enemyCollider in enemyColliders)
        {
            float distance = Vector3.Distance(enemyCollider.transform.position, currentPosition);
            if (distance < minDistance)
            {
                nearest = enemyCollider.gameObject;
                minDistance = distance;
            }
        }

        return nearest;
    }

    private void CheckCombatStatus()
    {
        GameObject nearestEnemy = FindNearestEnemy();

        if (nearestEnemy != null)
        {
            float distanceToEnemy = Vector3.Distance(transform.position, nearestEnemy.transform.position);

            if (!IsInCombat && distanceToEnemy <= combatRange)
            {
                EnterCombat();
            }
            else if (IsInCombat)
            {
                lastCombatTime = Time.time;
            }
        }

        if (IsInCombat && Time.time - lastCombatTime > combatExitTime)
        {
            ExitCombat();
        }
    }

    public void EnterCombat()
    {
        IsInCombat = true;
        lastCombatTime = Time.time;
        Debug.Log("전투 상태 진입");
    }

    public void ExitCombat()
    {
        IsInCombat = false;
        Debug.Log("전투 상태 종료");
    }
}