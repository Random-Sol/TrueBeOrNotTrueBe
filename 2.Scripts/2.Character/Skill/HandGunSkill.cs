using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class HandGunSkill : SkillBase
{
    private float ExplosionRadius = 5f;
    private float ExplosionDamage = 50f;
    private Vector3 ExplosionPosition;
    private ParticleSystem[] ExplosionEffect;
    private GameObject ExpolosionEffectObj;

    public override void InitializeSkill()
    {
        
        if (!SkillEffectsInitialized)
        {
            PlayerTransform = Shared.SharedIngameManager.PlayerObj.transform;
            GameObject Explosionobj = Shared.SharedResPoolManager.GetEffPrefab(Shared.SharedTableManager.ResEffect.Get(6).TypeName);
            ExpolosionEffectObj = Object.Instantiate(Explosionobj, PlayerTransform);
            ExplosionEffect = ExpolosionEffectObj.GetComponentsInChildren<ParticleSystem>();
            InitializeParticleCollision(ExplosionEffect);

            SkillEffectsInitialized = true;
        }
    }

    public override void PlaySkillEffect()
    {
        if (ExplosionEffect != null)
        {
            GameObject obj = Shared.SharedIngameManager.AIPlayerObj.Grenades.Peek();
            ExpolosionEffectObj.transform.SetParent(obj.transform);

            foreach (ParticleSystem effect in ExplosionEffect)
            {
                if (effect != null)
                {
                    ExplosionPosition = effect.transform.position;

                    effect.Stop();
                    ExpolosionEffectObj.transform.position = obj.transform.position;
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

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(ExplosionPosition, ExplosionRadius);
    }

    protected override void HandleSkillCollision(GameObject other)
    {
        StrikeDetectSensor sensor = other.gameObject.GetComponentInChildren<StrikeDetectSensor>();
        if (sensor != null)
        {
            float distance = Vector3.Distance(ExplosionPosition, other.transform.position);
            float finalDamage = ExplosionDamage;

            sensor.TouchTheSensor((int)finalDamage, PlayerTransform);
        }
    }
}
