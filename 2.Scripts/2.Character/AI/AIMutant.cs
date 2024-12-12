using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIMutant : AIMonster
{
    private void Start()
    {
        Init();
    }

    void Update() 
    {
        UpdateAI();
    }

    public override void Init()
    {
        base.Init();
        WalkSpeed = 1f;
        RunSpeed = 4.5f;
        MaxWaitTime = 12f;
        MinWaitTime = 4.2f;
        AttackDistance = 2.5f;
    }

  
}
