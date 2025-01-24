using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandGunSkill : SkillBase
{
    public float ExplosionRadius = 5f;
    public float ExplosionDamage = 50f;
    private Vector3 ExplosionPosition;
    private ParticleSystem[] ExplosionEffect;

    public override void InitializeSkill()
    {
        
        if (!SkillEffectsInitialized)
        {
            PlayerTransform = Shared.SharedIngameManager.PlayerObj.transform;
            GameObject Explosionobj = Shared.SharedResPoolManager.GetEffPrefab(Shared.SharedTableManager.ResEffect.Get(6).TypeName);
            GameObject obj = Object.Instantiate(Explosionobj, PlayerTransform);
            ExplosionEffect = obj.GetComponentsInChildren<ParticleSystem>();
            InitializeParticleCollision(ExplosionEffect);

            SkillEffectsInitialized = true;
        }
    }

    public override void PlaySkillEffect()
    {
        if (ExplosionEffect != null)
        {
            foreach (ParticleSystem effect in ExplosionEffect)
            {
                if (effect != null)
                {
                    ExplosionPosition = effect.transform.position;

                    effect.gameObject.SetActive(true);
                    effect.Stop();
                    effect.Play();
                    Shared.SharedIngameManager.StartCoroutine(DeactivateAfterPlay(effect));
                }
            }
            
            Collider[] colliders = Physics.OverlapSphere(ExplosionPosition, ExplosionRadius); // 범위 데미지 적용
            foreach (Collider hit in colliders)
            {
                HandleSkillCollision(hit.gameObject);
            }
        }
    }

    protected override void HandleSkillCollision(GameObject other)
    {
        StrikeDetectSensor sensor = other.GetComponentInChildren<StrikeDetectSensor>();
        if (sensor != null)
        {
            float distance = Vector3.Distance(ExplosionPosition, other.transform.position);
            float finalDamage = ExplosionDamage;

            sensor.TouchTheSensor((int)finalDamage, PlayerTransform);
        }
    }
}
