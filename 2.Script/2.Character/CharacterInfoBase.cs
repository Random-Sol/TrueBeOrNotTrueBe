using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CharacterInfoBase : MonoBehaviour
{
    protected string Name; // protected ´Â º¸¾È
    protected int Att;

    public abstract string MyName { get; }
    public abstract int FinishedDamage { get; }

    public virtual void Init(string _Name, int _Att)
    {
        Name = _Name;
        Att = _Att;
    }


}
