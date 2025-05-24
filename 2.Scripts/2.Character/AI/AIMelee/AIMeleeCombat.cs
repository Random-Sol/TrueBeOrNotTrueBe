using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class AIMeleeCombat : AICombatBase
{
    public EnemyFactoryManager OriginFactory { get; set; }

    public virtual void Hitting(eHITPOSTYPE hitPos, int damage, Transform target)
    {
        StartCoroutine(TakeDamage(damage));
        if (DistanceToPlayer <= AttackDistance)
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_ATTACK);
        }
        else
        {
            ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_RUN);
            NavAgent.SetDestination(target.position);
        }
    }

    private IEnumerator ReturnToPoolAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (this.OriginFactory != null)
        {
            this.OriginFactory.ReturnToPool(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
        ResetMonster();
    }

    private void ResetMonster()
    {
        // 몬스터 상태 초기화
        MonsterObj.CharNowHP = MonsterObj.FullHp;
        MonsterObj.IsDead = false;
        NavAgent.enabled = true;
        MonsterObj.enabled = true;
        IsDeadAct = false;

        // 센서 재활성화
        for (int n = 0; n < MonsterObj.SensorList.Count; n++)
        {
            MonsterObj.SensorList[n].EnableTrigger();
        }
        ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_IDLE);
    }

    protected IEnumerator TakeDamage(int _FinalDam)
    {
        if (MonsterObj.IsDead)
            yield break;

        float tickDam = 0;
        float damagePerTick = _FinalDam / 10f; // 데미지를 10번에 나눠서 처리
        float delayPerTick = 0.1f; // 각 tick마다의 대기 시간

        while (tickDam < _FinalDam && !MonsterObj.IsDead)
        {
            int remainingDamage = _FinalDam - (int)tickDam;
            int actualDamage = Mathf.Min((int)damagePerTick, remainingDamage);

            int damageToApply = ((actualDamage - MonsterObj.FinishedDefence) < 0) ? 1 : actualDamage;
            MonsterObj.CharNowHP -= damageToApply;

            if (MonsterObj.CharNowHP <= 0)
            {
                MonsterObj.CharNowHP = 0;
                for (int n = 0; n < MonsterObj.SensorList.Count; n++)
                {
                    MonsterObj.SensorList[n].DisableTrigger();
                }
                foreach (DamageDetectZone zone in MonsterObj.ZoneList)
                {
                    zone.ZoneOnOff(false);
                }
                MonsterObj.MonUiMiniStatWnd.SetRate(MonsterObj.HpRate);
                ChangeAniStateFromType(eANITYPECHAR.eANITYPECHAR_DEATH);
                IsDeadAct = true;
                StartCoroutine(ReturnToPoolAfterDelay(DefineEnums.DefineUtility._timeDisapperBody));
                TargetPlayer.GetComponent<Player>().TakeXp(MonsterObj.GiveXp);
                Shared.IngameManager.AddKill(MonsterObj.MonsterType);
                Shared.SharedIngameManager.ItemManager.DropItem(MonsterObj.MonsterType, this.transform);
                MonsterObj.IsDead = true;
                break;
            }
 
            tickDam += actualDamage; // 실제로 적용된 데미지를 tickDam에 추가
            MonsterObj.MonUiMiniStatWnd.SetRate(MonsterObj.HpRate); // UI 업데이트
            yield return new WaitForSeconds(delayPerTick); // 일정한 대기 시간
        }
    }
}
