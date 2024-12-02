using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : CharacterInfoBase
{
    int HP;

    public override string MyName { get { return Name; } }
    public override int FinishedDamage { get { return Att; } }

    public virtual void Init(string _Name, int _HP, int _Att)
    {
        Name = _Name;
        HP = _HP;
        Att = _Att;

    }
}
