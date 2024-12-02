using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;

public class StrikeDetectSensor : MonoBehaviour
{
    [SerializeField] eHITPOSTYPE Type;

    AIMonster OwnerObj;

    public void InitSet(AIMonster _Obj)
    {
        OwnerObj = _Obj;
    }

    public void TouchTheSensor(int _Damage, Transform _Target)
    {
        OwnerObj.Hitting(Type, _Damage, _Target);
    }

    public void DisableTrigger()
    {
        GetComponent<Collider>().enabled = false;
    }
}
