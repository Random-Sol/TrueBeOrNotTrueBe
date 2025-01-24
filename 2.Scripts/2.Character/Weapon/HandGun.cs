using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static AIBase;

public interface IThrowable
{
    void ThrowGrenade(Vector2 position);
}
public class HandGun : IWeapon, IThrowable  // 위치 weapon_r  // 공격 쿨타임 스킬 쿨타임을 만들어서 넣어야 할듯
{

    private float ReloadTime = 2f;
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
        Debug.Log(AIPlayerObj);
        UIMiniInfoBox = Shared.SharedUIManager.Get<UIMiniInfoBox>(eINGAMEUINAME.eINGAMEUINAME_MINIINFOBOX);
        MaxBulletCount = 12;
        NowBulletCount = MaxBulletCount;
        attackDistance = 15;
    }


    public void WeaponAttack()
    {
        
        if (!AIPlayerObj.IsReload)
        {
            if (AIPlayerObj.IsAttack)
            {
                if (!CastFireTouch())
                {
                    Debug.Log("범위 내 아무것도 없다!!");
                    Shared.SharedIngameManager.StopCoroutine(Showtext());
                    Shared.SharedIngameManager.StartCoroutine(Showtext());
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

    public bool CastFireTouch()
    {
        GameObject nearestEnemyObj = Shared.SharedIngameManager.AIPlayerObj.FindNearestEnemy();
        if (nearestEnemyObj == null) 
            return false;
        Transform nearestEnemy = nearestEnemyObj.transform;
        Vector3 directionToEnemy = (nearestEnemy.position - PlayerObj.transform.position).normalized;
        Vector3 rayStart = PlayerObj.transform.position + Vector3.up * 1;
        Ray ray = new Ray(rayStart, directionToEnemy);
        RaycastHit rHit;


        int lMask = 1 << LayerMask.NameToLayer("Enemy");
        lMask |= 1 << LayerMask.NameToLayer("Map");
            
        Debug.DrawRay(PlayerObj.transform.position, directionToEnemy + Vector3.up * 1, Color.red, 2f);
        if (Physics.Raycast(ray, out rHit, attackDistance, lMask))
        {
            Debug.Log(rHit.point);
            StrikeDetectSensor sensor = rHit.transform.GetComponentInChildren<StrikeDetectSensor>();
            if (sensor != null)
            {
                Debug.Log(rHit.point);
                StartEffect(rHit.point, eEFFECTTYPE.eEFFECTTYPE_ENEMYHIT);
                sensor.TouchTheSensor(PlayerObj.FinishedDamage, PlayerObj.transform);
                return true;
            }
            //switch (rHit.transform.tag)
            //{
            //    case "Terrain":
            //        StartEffect(rHit.point, eEFFECTTYPE.eEFFECTTYPE_MAPHIT);
            //        break;
            //    case "Topographical":
            //        StartEffect(rHit.point, eEFFECTTYPE.eEFFECTTYPE_TERRAINTOPOGRAPHICAL);
            //        break;
            //    case "EnHead":
            //    case "EnBody":
            //        Debug.Log(rHit);
            //        Debug.Log(rHit.transform.tag);
            //        StartEffect(rHit.point, eEFFECTTYPE.eEFFECTTYPE_ENEMYHIT);
            //        StrikeDetectSensor sensor = rHit.transform.GetComponentInChildren<StrikeDetectSensor>();
            //        sensor.TouchTheSensor(PlayerObj.FinishedDamage, PlayerObj.transform);
            //        break;
            //    default:
            //        Debug.Log(rHit.transform.name + "의 Tag가 이상합니다. 확인바랍니다.");
            //        break;
            //}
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
    private void StartEffect(Vector3 _Point, eEFFECTTYPE _Type)
    {
        GameObject prefab = Shared.ResPoolManager.GetEffPrefab(_Type);
        GameObject go = Object.Instantiate(prefab, _Point, Quaternion.identity);
        Object.Destroy(go, 2);
    }

    private IEnumerator Showtext()
    {
        UIActionText text = Shared.SharedIngameManager.UIActionText;
        text.gameObject.SetActive(true);
        text.AactionText.text = "범위 내 아무것도 없다!!";

        yield return new WaitForSeconds(2f);

        text.AactionText.text = string.Empty;
        text.gameObject.SetActive(false);

        yield return null;
    }

    public void ThrowGrenade(Vector2 _TouchPosition)
    {
        Camera mainCamera = Camera.main; // 터치 위치를 월드 좌표로 변환
        Vector3 touchWorldPosition = mainCamera.ScreenToWorldPoint(new Vector3(_TouchPosition.x, _TouchPosition.y, mainCamera.transform.position.y ));

        GameObject grenade = Shared.SharedIngameManager.PlayerWeaponManager.WeaponFactoryObj.GetGrenade();  // 수류탄 생성
        grenade.gameObject.SetActive(true);

        Vector3 throwDirection = (touchWorldPosition - grenade.transform.position).normalized; // 던지는 방향 계산
        throwDirection.y = 0.5f;  // 포물선 궤적을 위한 수직 성분 추가 // 위로 던지는 각도 조절
        throwDirection = throwDirection.normalized;

        float distance = Vector3.Distance(grenade.transform.position, touchWorldPosition); // 거리에 따른 힘 계산
        float throwForce = Mathf.Clamp(distance * 2f, 10f, 20f); // 거리에 따라 힘 조절
 
        Rigidbody rb = grenade.GetComponent<Rigidbody>(); // 수류탄에 힘 적용
        rb.AddForce(throwDirection * throwForce, ForceMode.Impulse);
    }
}


