using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SkillBase
{
    protected Transform PlayerTransform;
    protected bool SkillEffectsInitialized = false;
    public bool IsChargeSkill { get; protected set; }
    public abstract void InitializeSkill();
    public abstract void PlaySkillEffect();
    protected abstract void HandleSkillCollision(GameObject other);
    public void ProcessCollision(GameObject other)
    {
        HandleSkillCollision(other);
    }

    public virtual void PlayAttackEffect()
    {
        
    }

    protected virtual void InitializeParticleCollision(ParticleSystem[] particles)
    {
        if (particles != null)
        {
            foreach (ParticleSystem effect in particles)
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

    protected IEnumerator DeactivateAfterPlay(ParticleSystem particle)
    {
        yield return new WaitForSeconds(particle.main.duration + 0.2f);
        while (particle.particleCount > 0)
        {
            yield return null;
        }
    }
}
