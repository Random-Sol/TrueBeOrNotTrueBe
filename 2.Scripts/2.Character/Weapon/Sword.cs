using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Sword : IWeapon
{
    private AIPlayer AIPlayerObj;
    private Player PlayerObj;
    private UIMiniInfoBox UIMiniInfoBox;
    private BoxCollider BoxCollider;
    private float attackDistance;

    public Sword()
    {
        PlayerObj = Shared.SharedIngameManager.PlayerObj;
        AIPlayerObj = Shared.SharedIngameManager.AIPlayerObj;
        UIMiniInfoBox = Shared.SharedUIManager.Get<UIMiniInfoBox>(eINGAMEUINAME.eINGAMEUINAME_MINIINFOBOX);
        attackDistance = Shared.SharedTableManager.WeaponItemInfo.Get((int)(eWEAPONTYPE.eWEAPONTYPE_SWORD)).AttRange;
    }

    public void WeaponAttack()
    {
        if (BoxCollider == null)
        {
            DamageDetectZone sword = Shared.SharedIngameManager.PlayerObj.gameObject.GetComponentInChildren<DamageDetectZone>();
            BoxCollider = sword.GetComponent<BoxCollider>();
        }
        Shared.SharedIngameManager.StartCoroutine(Swing());
        Shared.SharedIngameManager.StopCoroutine(Swing());
    }


    private void StartEffect(Vector3 _Point, eEFFECTTYPE _Type)
    {
        GameObject prefab = Shared.ResPoolManager.GetEffPrefab(_Type);
        GameObject go = Object.Instantiate(prefab, _Point, Quaternion.identity);
        Object.Destroy(go, 2);
    }

    IEnumerator Swing()
    {
        yield return new WaitForSeconds(0.1f); // 0.2 초 대기
        BoxCollider.enabled = true;

        //2
        yield return new WaitForSeconds(1f); // 1 초 대기
        BoxCollider.enabled = false;

    }
    
}


