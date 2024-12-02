using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pet : CharacterInfoBase
{
    int Def;

    public override string MyName { get { return Name; } }
    public override int FinishedDamage { get { return Att; } }
    public int FinishedDefence { get { return Def; } }

    void Start()
    {
        //¿”Ω√
        Init("∆Í",2, 1);
        //
    }

    public virtual void Init(string _Name, int _Att, int _Def)
    {
        base.Init(_Name,_Att);
        Def = _Def;
    }
}
