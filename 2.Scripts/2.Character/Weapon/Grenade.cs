using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Grenade : MonoBehaviour
{
    private SkillBase ExplosionEffect;
    private bool HasExploded = false;
    private bool IsInitialized = false;  // 초기화 체크 플래그 추가

    private void Start()
    {
        ExplosionEffect = Shared.SharedIngameManager.PlayerWeaponManager.WeaponSkills[eWEAPONTYPE.eWEAPONTYPE_HANDGUN];
    }


    private void OnCollisionEnter(Collision collision)
    {
        if (!HasExploded && (collision.gameObject != Shared.SharedIngameManager.AIPlayerObj))
        {
            Debug.Log($"Collision with: {collision.gameObject.name}, Tag: {collision.gameObject.tag}");  // 디버그용
            Explode();
        }
    }

    private void Explode()
    {
        HasExploded = true;

        ExplosionEffect.PlaySkillEffect(/*transform.position*/);

        
        gameObject.SetActive(false); // 수류탄 오브젝트 비활성화
        HasExploded = false;
    }
}
