using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIZombie : AIMonster
{
    void Awake()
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
        WalkSpeed = 1.5f;
        RunSpeed = 4.5f;
        MaxWaitTime = 9f;
        MinWaitTime = 2f;
        AttackDistance = 3f;
    }
}
