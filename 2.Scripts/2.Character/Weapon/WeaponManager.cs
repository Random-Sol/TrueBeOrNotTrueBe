using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using DefineEnums;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UIElements;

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
    private bool IsGrenadeMode;
    private Coroutine GrenadeCoroutine;
    public WeaponFactory WeaponFactoryObj { get; private set; }

    public WeaponManager()
    {
        Weapons = new IWeapon[]
        {
            new Sword(),
            new HandGun(),
        };
        WeaponFactoryObj = new WeaponFactory();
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
        }
    }

    public void SetWeaponType(eWEAPONTYPE _WeaponType)
    {
        Debug.Log(WeaponTransform);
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

        WeaponFactoryObj.CreateObj(index, Shared.SharedTableManager.WeaponItemInfo.Get(index).PrefabName); // 무기 생성 및 공격력 설정
        Att = Shared.SharedTableManager.WeaponItemInfo.Get(index).Att;

        SetWeaponDictionary(_WeaponType);

        if (WeaponSkills.ContainsKey(_WeaponType)) // 스킬 초기화
        {
            WeaponSkills[_WeaponType].InitializeSkill();
        }
    }


    public void WeaponAttack()
    {
        Weapon.WeaponAttack();
    }

    public void ThrowSkill(Vector3 _Position)
    {
        if (!IsGrenadeMode && NowWeaPonType == eWEAPONTYPE.eWEAPONTYPE_HANDGUN)
        {
            IsGrenadeMode = true;
            if (GrenadeCoroutine != null)
                Shared.SharedIngameManager.StopCoroutine(GrenadeCoroutine);
            GrenadeCoroutine = Shared.SharedIngameManager.StartCoroutine(WaitForGrenadeTouchCoroutine());
            Debug.Log(GrenadeCoroutine);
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
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.phase == TouchPhase.Ended)
                {
                    if (Weapon is IThrowable throwable)
                    {
                        throwable.ThrowGrenade(touch.position);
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
