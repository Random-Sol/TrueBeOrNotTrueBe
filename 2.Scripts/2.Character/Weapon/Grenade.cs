using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grenade : MonoBehaviour
{
    private SkillBase ExplosionEffect;
    private bool HasExploded = false;

    private void Start()
    {
        ExplosionEffect = Shared.SharedIngameManager.PlayerWeaponManager.WeaponSkills[eWEAPONTYPE.eWEAPONTYPE_HANDGUN];
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (!HasExploded && (collision.gameObject != Shared.SharedIngameManager.AIPlayerObj.gameObject))
        {
            Explode();
        }
    }

    private void Explode()
    {
        HasExploded = true;
        
        ExplosionEffect.PlaySkillEffect(/*transform.position*/);

        Rigidbody rd = GetComponent<Rigidbody>();
        rd.velocity = Vector3.zero;
        rd.useGravity = false;
        rd.isKinematic = true;
        StartCoroutine(DeactivateAfterPlay());
        
    }

    IEnumerator DeactivateAfterPlay()
    {
        yield return new WaitForSeconds(1f);
        gameObject.SetActive(false);
        HasExploded = false;
    }
}
