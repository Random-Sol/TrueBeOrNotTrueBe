using UnityEngine;
using UnityEngine.UI;
using DefineEnums;

public class PlayerStatusWindow : UIStatusWindowBase
{
    [SerializeField] private Text PlayerNameText;
    [SerializeField] private CanvasGroup CanvasGroup;

    public override void InitData(string name, float rate = 1)
    {
        base.InitData(name, rate);
        PlayerNameText.text = name;
        //PlayerNameText.text = Shared.SharedIngameManager.AIPlayerObj.NickName.text;

    }

    protected override void Update()
    {
        if (Shared.SharedIngameManager.AIPlayerObj == null)
            return;

        if (gameObject.activeSelf)         // 비활성화 타이머
        {
            PassTime += Time.deltaTime;
            HpBar.transform.rotation = Shared.IngameManager.PlayerObj.ActionCamaraObject.transform.rotation;
            if (PassTime >= DefineUtility._visibleTime)
            {
                CanvasGroup.alpha = 0f;
                CanvasGroup.blocksRaycasts = false;
            }
        }
    }

    public override void WindowVisible(bool isOn)
    {
        if (isOn)
        {
            CanvasGroup.alpha = 1f;
            CanvasGroup.blocksRaycasts = true;
        }
        else
        {
            CanvasGroup.alpha = 0f;
            CanvasGroup.blocksRaycasts = false;
        }
        PassTime = 0;
    }


    public override void SetRate(float rate)
	{
		base.SetRate(rate);
		HPText.text = string.Format(Shared.SharedIngameManager.PlayerObj.CharNowHP + " / " + Shared.SharedIngameManager.PlayerObj.GetHPValue());
	}
}
// 나중에 상태이상등등을 표현할수있게 확장