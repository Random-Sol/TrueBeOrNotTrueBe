using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : CharacterInfoBase
{
    int HP;
    int Def;
    int NowHP;
    

    public float HPRate { get { return (float)NowHP / HP; } }
    public override string MyName { get { return Name; } }
    public override int FinishedDamage { get { return Att ; } } 
    public int FinishedDefence { get { return Def; } }

    void Start()
    {
        //임시
        Init("플레이어", 20, 5, 2);
        //
    }

    public virtual void Init(string _Name, int _Hp, int _Att, int _Def)
    {
        base.Init(_Name,_Att);
        HP = _Hp;
        Def = _Def;
    }

}
