using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerFactroy : ObjFatory
{
    public Player PlayerObj;
    public AIPlayer AIPlayerObj;
    public GameObject PlayerGameObj;

    public override GameObject CreateObj(string _Type)
    {
        ePLAYERTYPE type = ePLAYERTYPE.ePLAYERTYPE_GUNNER;
        switch (type)
        {
            case ePLAYERTYPE.ePLAYERTYPE_GUNNER:
                GameObject prefab = Shared.ResPoolManager.GetCharPrefab("Player");
                PlayerGameObj = GameObject.Find("PlayerStart");

                PlayerGameObj = Object.Instantiate(prefab, PlayerGameObj.transform.position, PlayerGameObj.transform.rotation);
                PlayerObj = PlayerGameObj.GetComponent<Player>();
                AIPlayerObj = PlayerGameObj.GetComponent<AIPlayer>();
                break;
        }

        return PlayerGameObj;
    }
}