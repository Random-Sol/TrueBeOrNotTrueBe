using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using DefineEnums;
using Unity.VisualScripting;
using UnityEngine;
using static AIBase;


public enum eWEAPONTYPE
{
    eWEAPONTYPE_SWORD   =1,
    eWEAPONTYPE_HANDGUN,
}

public class WeaponManager
{

    private IWeapon[] Weapons;
    public Dictionary<eWEAPONTYPE, SkillBase> WeaponSkills;
    public IWeapon Weapon;     // 접근점
    public eWEAPONTYPE NowWeaPonType;
    public int Att;
    Transform WeaponTransform;
    GameObject WeaponObj;
    private Coroutine GrenadeCoroutine;
    private float GrenadeDelay = 0.52f;
    private bool IsGrenadeMode;
    private AvartarManager AvartartManagerObj;
    public WeaponFactory WeaponFactoryObj { get; private set; }
	private FireCtrl MuzzleFlash;


	public WeaponManager()
    {
        Weapons = new IWeapon[]
        {
            new Sword(),
            new HandGun(),
        };
        WeaponFactoryObj = new WeaponFactory();
        AvartartManagerObj = Shared.SharedAvartartManager;
        InitializeWeaponSkills();
    }

    private void InitializeWeaponSkills()
    {
        WeaponSkills = new Dictionary<eWEAPONTYPE, SkillBase>();
        IsGrenadeMode = false;
	}

    public void Initialize(Transform playerWeaponTransform)
    {
        WeaponTransform = playerWeaponTransform;
        WeaponFactoryObj.Initialize(WeaponTransform);
    }

    public void SetInitWeapon()
    {
        for (int i = 0; i < Weapons.Length; i++)
        {
            int index = i + 1;
            GameObject obj = Shared.SharedResPoolManager.GetWeaponPreFab(Shared.SharedTableManager.WeaponItemInfo.Get(index).PrefabName);
            WeaponFactoryObj.SetObject(obj, index);
			//if (obj.name == Shared.SharedResPoolManager.GetWeaponPreFab(Shared.SharedTableManager.WeaponItemInfo.Get((int)eWEAPONTYPE.eWEAPONTYPE_HANDGUN).PrefabName).name)
   //         {
   //             MuzzleFlash = obj.gameObject.GetComponentInChildren<FireCtrl>();
   //             MuzzleFlash.enabled = false;
			//	//MuzzleFlash.gameObject.SetActive(true);
			//	Debug.Log(MuzzleFlash); 
			//}
        }
    }

    public void SetWeaponType(eWEAPONTYPE _WeaponType)
    {
        if (WeaponTransform != null)
        {
            foreach (Transform child in WeaponTransform)
            {
                child.gameObject.SetActive(false);
            }
        }
        int index = (int)_WeaponType;

        NowWeaPonType = _WeaponType;
        Weapon = Weapons[(int)_WeaponType - 1];  // -1은 웨폰인덱스 0부터

        SetWeaponAniType(_WeaponType);

        GameObject obj = WeaponFactoryObj.CreateObj(index, Shared.SharedTableManager.WeaponItemInfo.Get(index).PrefabName); // 무기 생성 및 공격력 설정
        Att = Shared.SharedTableManager.WeaponItemInfo.Get(index).Att;

        SetWeaponDictionary(_WeaponType);

        if (WeaponSkills.ContainsKey(_WeaponType)) // 스킬 초기화
        {
            WeaponSkills[_WeaponType].InitializeSkill();
        }
        
        AvartartManagerObj.SyncWeaponWithPlayer(_WeaponType, obj);


		if (obj.name == Shared.SharedResPoolManager.GetWeaponPreFab(Shared.SharedTableManager.WeaponItemInfo.Get((int)eWEAPONTYPE.eWEAPONTYPE_HANDGUN).PrefabName).name)
		{
			MuzzleFlash = obj.gameObject.GetComponentInChildren<FireCtrl>();
            //MuzzleFlash.enabled = false;
			//MuzzleFlash.gameObject.SetActive(true);
		}
	}

    public void WeaponAttack()
    {
        if (Shared.SharedIngameManager.AIPlayerObj.IsReload)
            return;
 
        Weapon.WeaponAttack();
        if (NowWeaPonType == eWEAPONTYPE.eWEAPONTYPE_HANDGUN)
        {
			MuzzleFlash.Fire();
		}
       
	}

    public void ThrowSkill(Vector3 _Position)
    {
        if (!IsGrenadeMode && NowWeaPonType == eWEAPONTYPE.eWEAPONTYPE_HANDGUN)
        {
            IsGrenadeMode = true;
            if (GrenadeCoroutine != null)
                Shared.SharedIngameManager.StopCoroutine(GrenadeCoroutine);
            GrenadeCoroutine = Shared.SharedIngameManager.StartCoroutine(WaitForGrenadeTouchCoroutine());
        }
    }

    private void SetWeaponAniType(eWEAPONTYPE _WeaponType)
    {
        Animator animator = Shared.SharedIngameManager.AIPlayerObj.Animator;
        switch (_WeaponType)
        {
            case eWEAPONTYPE.eWEAPONTYPE_HANDGUN:
                animator.SetBool("IsGun", true);
                animator.SetBool("IsSword", false);
                break;
            case eWEAPONTYPE.eWEAPONTYPE_SWORD:
                animator.SetBool("IsSword", true);
                animator.SetBool("IsGun", false);
                break;
        }
    }

    private void SetWeaponDictionary(eWEAPONTYPE _WeaponType)
    {
        if (_WeaponType == eWEAPONTYPE.eWEAPONTYPE_SWORD)
        {
            if (!WeaponSkills.ContainsKey(_WeaponType))
                WeaponSkills.Add(eWEAPONTYPE.eWEAPONTYPE_SWORD, new SwordSkill());
        }
        else if (_WeaponType == eWEAPONTYPE.eWEAPONTYPE_HANDGUN)
        {
            if (!WeaponSkills.ContainsKey(_WeaponType))
                WeaponSkills.Add(eWEAPONTYPE.eWEAPONTYPE_HANDGUN, new HandGunSkill());
        }
    }

    private IEnumerator WaitForGrenadeTouchCoroutine()
    {
        while (IsGrenadeMode)
        {
            //Debug.Log(Input.touchCount); 이건 모바일환경에서만 확인이 가능하다
            if (Input.GetMouseButtonDown(0))
            {
                RaycastHit rHit;
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

                int mask = 1 << LayerMask.NameToLayer("Map");
                mask |= 1 << LayerMask.NameToLayer("Enemy");
                if (Physics.Raycast(ray, out rHit, 20, mask))
                {
                    Shared.SharedIngameManager.AIPlayerObj.PlaySkillAnimation(eANITYPECHAR.eANITYPECHAR_SKILL1);
                    yield return new WaitForSeconds(GrenadeDelay); 
                    if (Weapon is IThrowable throwable)
                    {
                        throwable.ThrowGrenade(rHit.point);
                    }
                    ResetGrenadeMode();
                    yield break;
                }

            }
            yield return null;
        }
    }

    private void ResetGrenadeMode()
    {
        IsGrenadeMode = false;
        GrenadeCoroutine = null;
    }
}
