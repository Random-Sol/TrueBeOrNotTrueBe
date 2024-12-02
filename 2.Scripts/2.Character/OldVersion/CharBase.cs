using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CharBase : MonoBehaviour
{
    protected string _name;
    protected int _att;
    protected int _def;
    protected int _hp;


    public bool _isDead { get; set; }

    public abstract float _hpRate { get; }
    public abstract string _myName { get; }
    public abstract int _finishedDamage { get; }
    public abstract int _finishedDefence { get; }

    public virtual void InitializeDate(string name, int att, int def, int hp)
    {
        _name = name;
        _att = att;
        _def = def;
        _hp = hp;
    }
}
