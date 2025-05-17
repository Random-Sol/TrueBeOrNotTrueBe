using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatusWindow : UIStatusWindowBase
{
    [SerializeField] private Text PlayerNameText;

    public override void InitData(string name, float rate = 1)
    {
        base.InitData(name, rate);

        PlayerNameText.text = Shared.SharedIngameManager.AIPlayerObj.NickName.ToString();
    }

    protected override void Update()
    {
        base.Update();

        HPText.text = string.Format(Shared.SharedIngameManager.PlayerObj.CharNowHP + " / " + Shared.SharedIngameManager.PlayerObj.GetHPValue());
    }
}
// 나중에 상태이상등등을 표현할수있게 확장