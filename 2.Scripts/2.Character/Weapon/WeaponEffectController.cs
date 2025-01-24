using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using Photon.Realtime;
using UnityEngine;

public class WeaponEffectController : MonoBehaviour
{
    private WeaponManager WeaponManager;
    private eWEAPONTYPE CurrentWeaponType;

    private void Start()
    {
        WeaponManager = Shared.SharedIngameManager.PlayerWeaponManager;
    }

    public void GetWeaponParticle(eWEAPONTYPE _WeaponType)
    {
        CurrentWeaponType = _WeaponType;
        //WeaponManager.WeaponSkills[_WeaponType].InitializeSkill();
    }

    public void PlaySkillEffect()
    {
        Debug.Log(CurrentWeaponType);
        if (CurrentWeaponType == eWEAPONTYPE.eWEAPONTYPE_SWORD)
        {
            WeaponManager.WeaponSkills[CurrentWeaponType].PlaySkillEffect();   
        }
        else if (CurrentWeaponType == eWEAPONTYPE.eWEAPONTYPE_HANDGUN)
        {
            WeaponManager.WeaponSkills[CurrentWeaponType].PlaySkillEffect();
        }
    }

    public void PlayAttackEffect()
    {
        if (CurrentWeaponType == eWEAPONTYPE.eWEAPONTYPE_SWORD)
        {
            WeaponManager.WeaponSkills[CurrentWeaponType].PlayAttackEffect();
        }
        else if (CurrentWeaponType == eWEAPONTYPE.eWEAPONTYPE_HANDGUN)
        {
            WeaponManager.WeaponSkills[CurrentWeaponType].PlayAttackEffect();
        }
        
    }

    public void HandleParticleCollision(GameObject other)
    {
        WeaponManager.WeaponSkills[CurrentWeaponType].ProcessCollision(other);
    }


    //private GameObject GrenadeObj;
    //public ParticleSystem[] SlashEffects;    // 파티클 시스템 참조
    //public ParticleSystem[] ChargeSlashEffects;
    //private Vector3 SlashRotation = new Vector3(220f, -80f, 0f); // 검의 궤적
    //private bool IsChargeAttack;

    //public void GetWeaponParticle(eWEAPONTYPE _WeaponType)
    //{
    //    Transform playerTransform = Shared.SharedIngameManager.PlayerObj.transform;
    //    switch (_WeaponType)
    //    {
    //        case eWEAPONTYPE.eWEAPONTYPE_SWORD:
    //            GameObject SlashObj = Shared.SharedResPoolManager.GetEffPrefab(Shared.SharedTableManager.ResEffect.Get(4).TypeName);
    //            GameObject obj = Object.Instantiate(SlashObj, Shared.SharedIngameManager.PlayerObj.transform);
    //            obj.transform.localPosition = new Vector3(0, 1.5f, 1f);
    //            obj.transform.localRotation = Quaternion.Euler(SlashRotation);
    //            SlashEffects = obj.GetComponentsInChildren<ParticleSystem>();
    //            InitializeParticleCollision(SlashEffects);

    //            ParticleCollisionDetector detector = obj.GetComponent<ParticleCollisionDetector>(); // 충돌 감지 스크립트
    //            detector.Initialize(this);

    //            SlashObj = Shared.SharedResPoolManager.GetEffPrefab(Shared.SharedTableManager.ResEffect.Get(5).TypeName);
    //            obj = Object.Instantiate(SlashObj, Shared.SharedIngameManager.PlayerObj.transform);
    //            obj.transform.localPosition = new Vector3(0, 1f, 0);
    //            obj.transform.localRotation = Quaternion.identity;
    //            ChargeSlashEffects = obj.GetComponentsInChildren<ParticleSystem>();
    //            InitializeParticleCollision(ChargeSlashEffects);

    //            detector = obj.GetComponent<ParticleCollisionDetector>();
    //            detector.Initialize(this);
    //            break;
    //        case eWEAPONTYPE.eWEAPONTYPE_HANDGUN:
    //            GameObject Explosionobj = Shared.SharedResPoolManager.GetEffPrefab(Shared.SharedTableManager.ResEffect.Get(6).TypeName);

    //            Debug.Log(GrenadeObj);


    //            break;
    //    }

    //}

    //private void InitializeParticleCollision(ParticleSystem[] _Particle)
    //{
    //    if (_Particle != null)
    //    {
    //        foreach (ParticleSystem effect in _Particle)
    //        {
    //            if (effect != null)
    //            {
    //                ParticleSystem.CollisionModule collision = effect.collision;
    //                collision.enabled = true;
    //                collision.sendCollisionMessages = true;
    //                collision.collidesWith = LayerMask.GetMask("Enemy");
    //            }
    //        }
    //    }
    //}

    //public void HandleParticleCollision(GameObject _Other)
    //{
    //    StrikeDetectSensor sensor = _Other.GetComponentInChildren<StrikeDetectSensor>();
    //    Debug.Log(sensor);
    //    Player player = Shared.SharedIngameManager.PlayerObj;
    //    int damage = player.FinishedDamage;
    //    if (sensor != null)
    //    {

    //        sensor.HitType = DefineEnums.eHITPOSTYPE.HITPOSTYPE_BODY;

    //        if (IsChargeAttack)
    //        {
    //            damage += Shared.SharedTableManager.WeaponItemInfo.Get(1).Skill1Damage;
    //        }
    //        sensor.TouchTheSensor(damage, player.transform);
    //    }
    //    IsChargeAttack = false;
    //    damage = 0;
    //}

    //public void PlaySlashEffect()
    //{
    //    if (SlashEffects != null)
    //    {
    //        foreach (ParticleSystem effect in SlashEffects)
    //        {
    //            if (effect != null)
    //            {
    //                effect.gameObject.SetActive(true);
    //                effect.Stop();
    //                effect.Play();
    //                StartCoroutine(DeactivateAfterPlay(effect));
    //            }
    //        }
    //    }
    //}

    //public void PlayChargeSlashEffect()
    //{
    //    if (ChargeSlashEffects != null )
    //    {
    //        foreach (ParticleSystem effect in ChargeSlashEffects)
    //        {
    //            if (effect != null)
    //            {
    //                effect.gameObject.SetActive(true);
    //                effect.Stop();
    //                effect.Play();
    //                StartCoroutine(DeactivateAfterPlay(effect));
    //            }
    //        }
    //    }
    //    IsChargeAttack= true;
    //}
    //private IEnumerator DeactivateAfterPlay(ParticleSystem _Particle)
    //{
    //    yield return new WaitForSeconds(_Particle.main.duration + 0.2f); // 충돌 감지를 위한 대기 시간 추가

    //    while (_Particle.particleCount > 0) // 파티클이 모두 소멸되었는지 확인
    //    {
    //        yield return null;
    //    }
    //    //_Particle.gameObject.SetActive(false);
    //}

}
// 충돌처리 콜라이더 없이 하는법 애니메이션에서 이벤트로 시점을 처리

