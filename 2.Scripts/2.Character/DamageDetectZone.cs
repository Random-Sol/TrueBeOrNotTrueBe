using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageDetectZone : MonoBehaviour
{
    BoxCollider ZoneRange;
    Monster MonsterObj;
    Player PlayerObj;

    public int MonsterFinishedDamage { get { return MonsterObj.FinishedDamage; } }
    public int PlayerFinishedDamage { get { return PlayerObj.FinishedDamage; } }
    public void IniteSet(Monster _Owner)
    {
        MonsterObj = _Owner;
        ZoneRange = GetComponent<BoxCollider>();
    }

    public void IniteSet(Player _Owner, BoxCollider _Zone)
    {
        PlayerObj = _Owner;
        ZoneRange = _Zone;

    }

    public void ZoneOnOff(bool IsOn)
    {
        ZoneRange.enabled = IsOn;
    }
}
