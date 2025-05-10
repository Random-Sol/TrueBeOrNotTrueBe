using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;

public class StrikeDetectSensor : MonoBehaviour
{
    [SerializeField] eHITPOSTYPE Type;

    AIMonster AIMonsterObj;
    AIPlayer AIPlayerObj;

    public eHITPOSTYPE HitType
    {  get { return Type; } set { Type = value; } }

    public void InitSet(AIMonster _Obj)
    {
        AIMonsterObj = _Obj;
    }
    public void Initset(AIPlayer _Obj)
    {
        AIPlayerObj = _Obj;
    }

    public void TouchTheSensor(int _Damage, Transform _Target)
    {
        AIMonsterObj.Hitting(Type, _Damage, _Target);
    }

    public void DisableTrigger()
    {
        GetComponent<Collider>().enabled = false;
    }

    public void EnableTrigger()
    { 
        GetComponent<Collider>().enabled = true;
    }
}
