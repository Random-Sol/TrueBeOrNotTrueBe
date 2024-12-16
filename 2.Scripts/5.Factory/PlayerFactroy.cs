using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class PlayerFactroy : ObjFatory
{
    

    public override GameObject CreateObj(int _CharIndex, string _Name, int _Count = 1)
    {
        ePLAYERTYPE type = (ePLAYERTYPE)_CharIndex;
        GameObject PlayerGameObj;
        GameObject prefab = Shared.ResPoolManager.GetCharPrefab("Player");
        GameObject PlayerTransform = GameObject.Find("PlayerStart");
        //PlayerGameObj = Object.Instantiate(prefab, PlayerTransform.transform.position, PlayerTransform.transform.rotation);
        PlayerGameObj = PhotonNetwork.Instantiate("Player", PlayerTransform.transform.position, PlayerTransform.transform.rotation);
        switch (type)
        {
            case ePLAYERTYPE.ePLAYERTYPE_GUNNER:
                Player PlayerObj = PlayerGameObj.GetComponent<Player>();
                AIPlayer AIPlayerObj = PlayerGameObj.GetComponent<AIPlayer>();
                //PlayerObj.IsDead = false;
                break;
        }
        return PlayerGameObj;
    }

    public override void SetObject(GameObject _Obj, int _Index, int _Count = 1)
    {

    }

    public override GameObject GetObject(string _Name, int _Index)
    {
        return null; 
    }
}