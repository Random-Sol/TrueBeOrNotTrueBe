using DefineEnums;
using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class AIPlayer : AIBase, IPunObservable
{
    // 플레이어 제어 관련
    [Header("제어 정보")]
    [SerializeField] float WalkSpeed = 2f;
    [SerializeField] float RunSpeed = 4.5f;
    [SerializeField] float JumpHeight = 3.0f;
    [SerializeField] public Transform WeaponHolder_r;
    [SerializeField] public Transform WeaponHolder_l;
    Rigidbody PlayerRD;
    float RotY = 60;
    float CurrentSpeed = 1f;
    float yRotation;
    float xRotation;

    public int WeaponDamage { get; set; }
    public bool IsJumping { get; set; }
    public bool IsAttack { get; set; }
    public bool IsJump { get; set; }
    public bool IsRun { get; set; }
    public bool IsSkill1 { get; set; }
    public int PotionCount { get; set; }

    //참조정보
    UIMiniInfoBox UiMiniInfoBox;
    WeaponManager WeaponManager;
    PhotonView PlayerPhotonView;
    WeaponEffectController WeaponEffectController;
	private UIPopupFactory UIPopupFactoryObj;
	//
	JoystickBase Joystick;
    UICameraRot UICameraRotObj;
    public Text NickName { get; set; }
    //
    float combatRange ; // 전투 시작 거리
    float combatExitTime = 0.5f; // 전투 종료까지의 시간
    bool IsInCombat = false;
    float lastCombatTime;
    // 
    public bool IsReload { get; set; }
    float ReloadTime = 1.5f;
    int MaxBulletCount = 12;
    float PassReloadTime;
    int NowBulletCount;
    int GrenadeCount;
    public Stack<GameObject> Grenades { get; set; }
    PlayerStatusWindow PlayerMiniState;
    DamagePopUP DamagePopup;

	private void Start()
    {
        //Init();

        Joystick = Shared.SharedUIManager.Joystick;
        PlayerPhotonView = gameObject.GetComponent<PhotonView>();
        PlayerObj = Shared.SharedIngameManager.PlayerObj;
		//
		Grenades = new Stack<GameObject>();
    }

    void Update()
    {
        if (PlayerPhotonView.IsMine == false)
        {
            return;
        }
		if (Shared.SharedIngameManager.CurrentState == eINGAMESTATE.eINGAMESTATE_RESULT)
		{
			ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_IDLE);
			return;
		}

		if (PlayerObj.IsDead || Shared.IngameManager.CurrentState != eINGAMESTATE.eINGAMESTATE_PLAY)
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_DEATH);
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

        if (!PlayerObj.IsManualCameraControl)
        {
            UICameraRotObj.CamPivot.rotation = Quaternion.Slerp(UICameraRotObj.CamPivot.rotation, UICameraRotObj.TargetRotation, 3 * Time.deltaTime);
        }
        else if (PlayerObj.IsManualCameraControl)
        {
            if (PlayerObj != null && PlayerObj.ActionCamaraObject != null)
            {
                Transform playerTransform = PlayerObj.transform;
                Transform cameraTransform = PlayerObj.ActionCamaraObject.transform;

                UICameraRotObj.TargetRotation = Quaternion.Euler(new Vector3(cameraTransform.rotation.eulerAngles.x, playerTransform.rotation.eulerAngles.y, 0));
                Quaternion currentRotation = UICameraRotObj.CamPivot.rotation;
                UICameraRotObj.XAngle = currentRotation.eulerAngles.x;
                UICameraRotObj.YAngle = currentRotation.eulerAngles.y;
                UICameraRotObj.CamPivot.rotation = Quaternion.Slerp(UICameraRotObj.CamPivot.rotation, UICameraRotObj.TargetRotation, 80f * Time.deltaTime);
            }
        }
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
        // 포톤
        PlayerPhotonView = GetComponent<PhotonView>();
        string networkName = PlayerPhotonView.Owner.NickName;
        if (PlayerObj != null)
        {
            PlayerObj.SetNickname(networkName);
        }
        if (PlayerPhotonView.IsMine)
        {
            Shared.SharedIngameManager.AIPlayerObj = this; // 내가 조종하는 놈만 등록
        }
        //
        UICameraRotObj = GameObject.Find("CamRotator").GetComponent<UICameraRot>();
        UICameraRotObj.InitCameraRot();

        //
        WeaponEffectController = gameObject.GetComponentInChildren<WeaponEffectController>();
        WeaponEffectController.GetWeaponParticle(eWEAPONTYPE.eWEAPONTYPE_HANDGUN);
        //
        PlayerObj = Shared.SharedIngameManager.PlayerObj;
        AniController = GetComponentInChildren<Animator>();
        PlayerRD = GetComponentInChildren<Rigidbody>();
        UiMiniInfoBox = Shared.UIManager.Get<UIMiniInfoBox>(eINGAMEUINAME.eINGAMEUINAME_MINIINFOBOX);
        NowBulletCount = MaxBulletCount;
        Shared.SharedUIManager.IsPaused = true;
        PlayerObj.IsDead = false;
        IsReload = false;
        IsJumping = false;
        IsAttack = false;
        IsRun = false;
        IsJump = false;

		PlayerMiniState = gameObject.GetComponentInChildren<PlayerStatusWindow>();
        if (PlayerMiniState != null)
        {
            PlayerMiniState.InitData(networkName); // NickName.text 대신 networkName 전달
            PlayerMiniState.WindowVisible(false);
        }
        PlayerMiniState.WindowVisible(false);

        WeaponManager = Shared.SharedIngameManager.PlayerWeaponManager;
        //
        WeaponManager.Initialize(WeaponHolder_r);
        WeaponManager.SetInitWeapon(); //기초무기세팅
        WeaponManager.SetWeaponType(eWEAPONTYPE.eWEAPONTYPE_HANDGUN);
        WeaponDamage = WeaponManager.Att;
        combatRange = (WeaponManager.NowWeaPonType == eWEAPONTYPE.eWEAPONTYPE_HANDGUN) ? 3 : 10;
        Shared.SharedIngameManager.PlayerObj.SetWeaponDamage();
        //
        UIPopupFactoryObj = new UIPopupFactory(PlayerMiniState.transform, PlayerObj);
		int index = Shared.SharedTableManager.UIPrefab.Get(16).Index;
		GameObject obj = Shared.SharedResPoolManager.GetUIPreFab(Shared.SharedTableManager.UIPrefab.Get(index).PrefabName);
        UIPopupFactoryObj.SetObject(obj, index, 5, PlayerMiniState.transform);
	}


    protected override void UpdateAI() // 나중에 무기타입을 넣어볼 예정 // 이동하면서 공격같은걸 할려면 어떻게해야하지?? 찾아보니 애니메이션 블랜드를 사용해야하나? 그리고 효과적인 애니메이터 설정
    {
        if (PlayerObj.IsDead)
        {
            Debug.Log(NowAniType);
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_DEATH);
            return;
        }
        else if (IsReload)
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_RELOAD);
            return;
        }
        if (NickName != null)
        {
            NickName.transform.rotation = Shared.IngameManager.PlayerObj.ActionCamaraObject.transform.rotation;
        }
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
        if (IsReload)
            return;
        EnterCombat();
    }
    protected override void Death()
    {
        ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_DEATH);
        AniController.SetBool("IsDead", true);
        PlayerObj.IsDead = true;
        
        Debug.Log(PlayerObj.IsDead);
    }


    protected void ConversionCondition()
    {
        if (!Input.anyKey)
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_IDLE);
        }
        if ((Input.GetKeyDown(KeyCode.Space) || IsJump) && !IsJumping)
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_JUMP);
            Jump();
            IsJump = false;
        }
        if (/*Input.GetButtonDown("Fire1") ||*/ IsAttack)
        {
            WeaponManager.WeaponAttack();
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_ATTACK);
            AniController.Play("GunAttack", 0, 0f);
            IsAttack = false;
        }
        if (IsSkill1 == true)
        {
            if (WeaponManager.NowWeaPonType == eWEAPONTYPE.eWEAPONTYPE_HANDGUN)
            {
                WeaponManager.ThrowSkill(WeaponHolder_l.position);
            }
            IsSkill1 = false;
        }

    }

    public void GetDamage(int _Damage)
    {
        int finalDam = _Damage - PlayerObj.FinishedDefence;
        finalDam = (finalDam <= 0) ? 1 : finalDam;
        StartCoroutine(TakeDamage(finalDam));   
        if (PlayerObj.CharNowHP <= 0)
        {
            PlayerObj.CharNowHP = 0;
            //GetComponent<CapsuleCollider>().enabled = false;
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_DEATH);

            Death();
            
            Debug.Log("YOU DIE");
        }
        Debug.Log("확인");
        GameObject damagePopupObj = UIPopupFactoryObj.GetObject(Shared.SharedTableManager.UIPrefab.Get(16).PrefabName, 16);
        Debug.Log(damagePopupObj);
        DamagePopUP damagePopup = damagePopupObj.GetComponent<DamagePopUP>();
        Debug.Log(damagePopup);
        damagePopup.Setup(finalDam);

        StartCoroutine(ReturnPopupAfterAnimation(damagePopupObj));
        //UiMiniInfoBox.SetHpRate(PlayerObj.HpRate);
    }

    private void OnTriggerEnter(Collider _Other)
    {
        if (_Other.CompareTag("DamageZone"))
        {
            //PlayerObj.ActionCamaraObject.StartHitShake(1);
            //Shared.SharedMainCamera.Shake(1);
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

    public GameObject FindNearestEnemy() // 가까운 적찾기
    {
        GameObject nearest = null;
        float minDistance = Mathf.Infinity;
        Vector3 currentPosition = transform.position;

        int enemyLayerMask = 1 << LayerMask.NameToLayer("Enemy"); // "Enemy" 레이어의 마스크 생성
        Collider[] enemyColliders = Physics.OverlapSphere(currentPosition, 100f, enemyLayerMask);    // 특정 반경 내의 모든 콜라이더 찾기

        if (enemyColliders == null)
            return null;

        foreach (Collider enemyCollider in enemyColliders)
        {
            float distance = Vector3.Distance(enemyCollider.transform.position, currentPosition);
			if (distance < minDistance && enemyCollider.gameObject.activeSelf)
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
        }

        if (IsInCombat && Time.time - lastCombatTime > combatExitTime)
            ExitCombat();

    }

    public void EnterCombat()
    {
        IsInCombat = true;
        lastCombatTime = Time.time;
    }

    public void ExitCombat()
    {
        IsInCombat = false;
        Debug.Log("전투 상태 종료");
    }

    public void PlaySkillAnimation(eANITYPECHAR _Type)
    {
        ChangeAniStateFromType(_Type);
    }

    private IEnumerator TakeDamage(int _FinalDam)
    {
        float delayPerTick = 0.1f; // 각 tick마다의 대기 시간
        int remainingDamage = _FinalDam; // 남은 데미지를 추적

        while (remainingDamage > 0)
        {
            int damagePerTick = Mathf.Min(_FinalDam / 10, remainingDamage); // 남은 데미지와 분할된 데미지 중 작은 값 선택
            int actualDamage = Mathf.Max((damagePerTick - PlayerObj.FinishedDefence), 1); // 방어력 적용 후 최소 데미지 1 보장

            PlayerObj.CharNowHP -= actualDamage;
            remainingDamage -= actualDamage;

            if (PlayerObj.CharNowHP <= 0)
            {
                PlayerObj.CharNowHP = 0;
                UiMiniInfoBox.SetHpRate(PlayerObj.HpRate);
                PlayerMiniState.SetRate(PlayerObj.HpRate);

				break;
            }

            // UI 업데이트
            UiMiniInfoBox.SetHpRate(PlayerObj.HpRate);
            PlayerMiniState.SetRate(PlayerObj.HpRate);
			Debug.Log("여기다3");
			yield return new WaitForSeconds(delayPerTick); // 일정한 대기 시간
        }
    }

    private IEnumerator ReturnPopupAfterAnimation(GameObject popup)
    {
        yield return new WaitForSeconds(1f);
        UIPopupFactoryObj.ReturnToPool(popup);
    }
}