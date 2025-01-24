using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordSkill : SkillBase
{
    private ParticleSystem[] AttackEffects;
    private ParticleSystem[] ChargeSlashEffects;
    private Vector3 slashRotation = new Vector3(220f, -80f, 0f);

    public override void InitializeSkill()
    {
        if (!SkillEffectsInitialized)
        {
            PlayerTransform = Shared.SharedIngameManager.PlayerObj.transform;
            GameObject slashObj = Shared.SharedResPoolManager.GetEffPrefab(Shared.SharedTableManager.ResEffect.Get(4).TypeName);
            GameObject obj = Object.Instantiate(slashObj, PlayerTransform);
            obj.transform.localPosition = new Vector3(0, 1.5f, 1f);
            obj.transform.localRotation = Quaternion.Euler(slashRotation);
            AttackEffects = obj.GetComponentsInChildren<ParticleSystem>();
            InitializeParticleCollision(AttackEffects);
            Debug.Log(obj);
            // 차지 슬래시 초기화
            slashObj = Shared.SharedResPoolManager.GetEffPrefab(Shared.SharedTableManager.ResEffect.Get(5).TypeName);
            obj = Object.Instantiate(slashObj, PlayerTransform);
            obj.transform.localPosition = new Vector3(0, 1f, 0);
            obj.transform.localRotation = Quaternion.identity;
            ChargeSlashEffects = obj.GetComponentsInChildren<ParticleSystem>();
            InitializeParticleCollision(ChargeSlashEffects);
            Debug.Log(obj);

            SkillEffectsInitialized = true;
        }
    }

    public override void PlaySkillEffect()
    {
        IsChargeSkill = true;
        if (ChargeSlashEffects != null)
        {
            foreach (ParticleSystem effect in ChargeSlashEffects)
            {
                if (effect != null)
                {
                    effect.gameObject.SetActive(true);
                    effect.Stop();
                    effect.Play();
                    Shared.SharedIngameManager.StartCoroutine(DeactivateAfterPlay(effect));
                }
            }
        }
    }

    public override void PlayAttackEffect()
    {
        if (AttackEffects != null)
        {
            foreach (ParticleSystem effect in AttackEffects)
            {
                if (effect != null)
                {
                    effect.gameObject.SetActive(true);
                    effect.Stop();
                    effect.Play();
                    Shared.SharedIngameManager.StartCoroutine(DeactivateAfterPlay(effect));
                }
            }
        }
        
    }

    protected override void HandleSkillCollision(GameObject other)
    {
        StrikeDetectSensor sensor = other.GetComponentInChildren<StrikeDetectSensor>();
        Player player = Shared.SharedIngameManager.PlayerObj;
        int damage = player.FinishedDamage;

        if (sensor != null)
        {
            sensor.HitType = DefineEnums.eHITPOSTYPE.HITPOSTYPE_BODY;
            if (IsChargeSkill)
            {
                damage += Shared.SharedTableManager.WeaponItemInfo.Get(1).Skill1Damage;
            }
            sensor.TouchTheSensor(damage, player.transform);
        }
        IsChargeSkill = false;
    }
}
