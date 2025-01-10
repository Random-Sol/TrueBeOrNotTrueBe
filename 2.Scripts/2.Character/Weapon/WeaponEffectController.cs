using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponEffectController : MonoBehaviour
{
    public GameObject SlashObj;
    public ParticleSystem[] SlashEffects;    // 파티클 시스템 참조
    public ParticleSystem[] ChargeSlashEffects;
    public Vector3 SlashRotation = new Vector3(50f, -80f, 0f); // 검의 궤적

    public void GetWeaponParticle(eWEAPONTYPE _WeaponType)
    {
        Transform playerTransform = Shared.SharedIngameManager.PlayerObj.transform;
        switch (_WeaponType)
        {
            case eWEAPONTYPE.eWEAPONTYPE_SWORD:
                SlashObj = Shared.SharedResPoolManager.GetEffPrefab(Shared.SharedTableManager.ResEffect.Get(4).TypeName);
                GameObject obj = Object.Instantiate(SlashObj, Shared.SharedIngameManager.PlayerObj.transform);
                obj.transform.localPosition = new Vector3(0, 1.5f, 1f);
                obj.transform.localRotation = Quaternion.Euler(SlashRotation);
                SlashEffects = obj.GetComponentsInChildren<ParticleSystem>();
                InitializeParticleCollision(SlashEffects);

                ParticleCollisionDetector detector = obj.GetComponent<ParticleCollisionDetector>(); // 충돌 감지 스크립트
                detector.Initialize(this);
                Debug.Log(detector);

                SlashObj = Shared.SharedResPoolManager.GetEffPrefab(Shared.SharedTableManager.ResEffect.Get(5).TypeName);
                obj = Object.Instantiate(SlashObj, Shared.SharedIngameManager.PlayerObj.transform);
                obj.transform.localPosition = new Vector3(0, 1f, 0);
                obj.transform.localRotation = Quaternion.identity;
                ChargeSlashEffects = obj.GetComponentsInChildren<ParticleSystem>();
                InitializeParticleCollision(ChargeSlashEffects);
                Debug.Log(ChargeSlashEffects);

                detector = obj.GetComponent<ParticleCollisionDetector>();
                detector.Initialize(this);
                Debug.Log(detector);
                break;
            case eWEAPONTYPE.eWEAPONTYPE_HANDGUN:
                break;
        }

    }

    private void InitializeParticleCollision(ParticleSystem[] _Particle)
    {
        if (_Particle != null)
        {
            foreach (ParticleSystem effect in _Particle)
            {
                if (effect != null)
                {
                    ParticleSystem.CollisionModule collision = effect.collision;
                    collision.enabled = true;
                    collision.sendCollisionMessages = true;
                    collision.collidesWith = LayerMask.GetMask("Enemy");
                }
            }
        }
    }
    
    public void HandleParticleCollision(GameObject _Other)
    {
        StrikeDetectSensor sensor = _Other.GetComponentInChildren<StrikeDetectSensor>();
        Debug.Log(sensor);
        if (sensor != null)
        {
            Player player = Shared.SharedIngameManager.PlayerObj;
            sensor.HitType = DefineEnums.eHITPOSTYPE.HITPOSTYPE_BODY;
            sensor.TouchTheSensor(player.FinishedDamage, player.transform);
        }
    }

    public void PlaySlashEffect()
    {
        if (SlashEffects != null)
        {
            foreach (ParticleSystem effect in SlashEffects)
            {
                if (effect != null)
                {
                    effect.gameObject.SetActive(true);
                    effect.Stop();
                    effect.Play();
                    StartCoroutine(DeactivateAfterPlay(effect));
                }
            }
        }
    }

    public void PlayChargeSlashEffect()
    {
        if (ChargeSlashEffects != null )
        {
            foreach (ParticleSystem effect in ChargeSlashEffects)
            {
                if (effect != null)
                {
                    effect.gameObject.SetActive(true);
                    effect.Stop();
                    effect.Play();
                    StartCoroutine(DeactivateAfterPlay(effect));
                }
            }
        }
    }
    private IEnumerator DeactivateAfterPlay(ParticleSystem _Particle)
    {
        yield return new WaitForSeconds(_Particle.main.duration + 0.2f); // 충돌 감지를 위한 대기 시간 추가

        while (_Particle.particleCount > 0) // 파티클이 모두 소멸되었는지 확인
        {
            yield return null;
        }
        //_Particle.gameObject.SetActive(false);
    }

}

