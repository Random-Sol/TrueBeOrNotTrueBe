using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterStatusWindow : UIStatusWindowBase
{
    private Monster LinkedMonster;

    public override void InitData(string name, float rate = 1)
    {
        base.InitData(name, rate);

        LinkedMonster = GetComponentInParent<Monster>();
    }

    protected override void Update()
    {
        base.Update();

        if (LinkedMonster != null && LinkedMonster.IsDead)
            WindowVisible(false);
    }

    public override void SetRate(float rate)
    {
        base.SetRate(rate);
        HPText.text = string.Format(LinkedMonster.CharNowHP + " / " + LinkedMonster.FullHp);
    }
}
// 나중에 상태이상등등을 표현할수있게 확장