using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageDetectZone : MonoBehaviour
{
    BoxCollider ZoneRange;
    Monster OwnerObj;

    public int _finishedDamage { get { return OwnerObj.FinishedDamage; } }

    public void IniteSet(Monster _Owner)
    {
        OwnerObj = _Owner;
        ZoneRange = GetComponent<BoxCollider>();
    }

    public void ZoneOnOff(bool IsOn)
    {
        ZoneRange.enabled = IsOn;
    }
}
