using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sword : IWeapon
{
    private AIPlayer AIPlayerObj;
    private Player PlayerObj;
    private UIMiniInfoBox UIMiniInfoBox;

    public Sword()
    {
        PlayerObj = Shared.SharedIngameManager.PlayerObj;
        AIPlayerObj = Shared.SharedIngameManager.AIPlayerObj;
        UIMiniInfoBox = Shared.SharedUIManager.Get<UIMiniInfoBox>(eINGAMEUINAME.eINGAMEUINAME_MINIINFOBOX);

    }

    public void WeaponAttack()
    {
        if (Input.GetButtonDown("Fire1"))
        {



        }
    }


    private void StartEffect(Vector3 _Point, EffectType _Type)
    {
        GameObject prefab = Shared.ResPoolManager.GetEffPrefab(_Type);
        GameObject go = Object.Instantiate(prefab, _Point, Quaternion.identity);
        Object.Destroy(go, 2);
    }
}
