using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static AIBase;

public class HandGun : IWeapon 
{

    private float ReloadTime = 1f;
    private int MaxBulletCount;
    private float PassReloadTime;
    private int NowBulletCount;
    private float attackDistance;
    private AIPlayer AIPlayerObj;
    private Player PlayerObj;
    private UIMiniInfoBox UIMiniInfoBox;

    public HandGun()
    {
        PlayerObj = Shared.SharedIngameManager.PlayerObj;
        AIPlayerObj = Shared.SharedIngameManager.AIPlayerObj;
        UIMiniInfoBox = Shared.SharedUIManager.Get<UIMiniInfoBox>(InGameUIName.MiniInfoBox);
        MaxBulletCount = 12;
        NowBulletCount = MaxBulletCount;
        attackDistance = 100;
    }


    public void WeaponAttack()
    {
        Shootting();
    }

    public void GetDamage(int _Damage)
    {
        int finalDam = _Damage - PlayerObj.FinishedDefence;
        finalDam = (finalDam <= 0) ? 1 : finalDam;
        PlayerObj.CharNowHP -= finalDam;
        if (PlayerObj.CharNowHP <= 0)
        {
            PlayerObj.CharNowHP = 0;
            PlayerObj.IsDead = true;
            //GetComponent<CapsuleCollider>().enabled = false;
            Debug.Log("YOU DIE");
        }
        UIMiniInfoBox.SetHpRate(PlayerObj.HpRate);
    }

    public void Shootting()
    {
        if (!AIPlayerObj.IsReload)
        {
            if (Input.GetButtonDown("Fire1"))
            {
                if (!CastFireTouch(Input.mousePosition))
                {
                    Debug.Log("아무것도 없다!!");
                }

                if (NowBulletCount-- > 0)
                {
                    Shared.SharedIngameManager.StopCoroutine(Reloadding());
                    UIMiniInfoBox.SetAttackGauge(NowBulletCount);

                }
                else if (NowBulletCount <= 0)
                {
                    AIPlayerObj.IsReload = true;
                    Shared.SharedIngameManager.StartCoroutine(Reloadding());
                }
            }
        }
    }

    public bool CastFireTouch(Vector3 _TouchPos)
    {
        RaycastHit rHit;
        Ray ray = PlayerObj.ActionCamaraObject.MyCam.ScreenPointToRay(_TouchPos);

        int lMask = 1 << LayerMask.NameToLayer("Enemy");
        lMask |= 1 << LayerMask.NameToLayer("Map");
        if (Physics.Raycast(ray, out rHit, attackDistance, lMask))
        {
            switch (rHit.transform.tag)
            {
                case "Terrain":
                    StartEffect(rHit.point, EffectType.MapHit);
                    break;
                case "Topographical":
                    StartEffect(rHit.point, EffectType.TerrainTopographical);
                    break;
                case "EnHead":
                case "EnBody":
                    Debug.Log(rHit.transform.tag);
                    StartEffect(rHit.point, EffectType.EnemyHit);
                    StrikeDetectSensor sensor = rHit.transform.GetComponent<StrikeDetectSensor>();
                    sensor.TouchTheSensor(PlayerObj.FinishedDamage, PlayerObj.transform);
                    break;
                default:
                    Debug.Log(rHit.transform.name + "의 Tag가 이상합니다. 확인바랍니다.");
                    break;
            }
            return true;
        }
        return false;
    }

    private IEnumerator Reloadding()
    {
        while (AIPlayerObj.IsReload)
        {
            PassReloadTime += Time.deltaTime;
            if (PassReloadTime >= ReloadTime * Time.deltaTime)
            {
                PassReloadTime = 0;
                UIMiniInfoBox.SetAttackGauge(++NowBulletCount);
                if (NowBulletCount >= MaxBulletCount)
                {

                    AIPlayerObj.IsReload = false;
                }
            }
            yield return null;
        }
    }
    private void StartEffect(Vector3 _Point, EffectType _Type)
    {
        GameObject prefab = Shared.ResPoolManager.GetEffPrefab(_Type);
        GameObject go = Object.Instantiate(prefab, _Point, Quaternion.identity);
        Object.Destroy(go, 2);
    }
    
}


