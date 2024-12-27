using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Unity.Mathematics;

public class PlayerFactroy : ObjFatory
{
    

    public override GameObject CreateObj(int _CharIndex, string _Name, int _Count = 1)
    {
        ePLAYERTYPE type = (ePLAYERTYPE)_CharIndex;
        GameObject PlayerGameObj = null;
        GameObject prefab = Shared.ResPoolManager.GetCharPrefab("Player");
        GameObject PlayerTransform = GameObject.Find("PlayerStart");
        //PlayerGameObj = Object.Instantiate(prefab, PlayerTransform.transform.position, PlayerTransform.transform.rotation);
        //if (PhotonNetwork.CurrentRoom != null)
        PlayerGameObj = PhotonNetwork.Instantiate("Characters/PlayerObj", PlayerTransform.transform.position, quaternion.identity/*PlayerTransform.transform.rotation*/, 0);
        switch (type)
        {
            case ePLAYERTYPE.ePLAYERTYPE_GUNNER:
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