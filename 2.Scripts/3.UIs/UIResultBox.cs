using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIResultBox : MonoBehaviour
{
    [SerializeField] Text TitleText;
    [SerializeField] RectTransform Contents;


    public void Open()
    {
        gameObject.SetActive(true);
        UIScoreBox scoreBox = Shared.SharedUIManager.Get<UIScoreBox>(DefineEnums.eINGAMEUINAME.eINGAMEUINAME_SCOREBOX);
        for (int i = 1; i <= Shared.SharedIngameManager.KilCountByMonster.Count; i++)
        {
            scoreBox.Open(i);
		}
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void OnClickNextStage()
    {

    }

    public void OnClickBackHome()
    {

    }
}
