using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class UIResultBox : MonoBehaviour
{
    [SerializeField] Text TitleText;
    [SerializeField] RectTransform Contents;
	[SerializeField] Text TotalCount;
    private int Total;
	public void Open()
    {
        gameObject.SetActive(true);
        if (Shared.SharedIngameManager.PlayerObj.IsDead == true)
        {
            TitleText.text = "YOU DIED";
			return;
        }
        GameObject scoreBox = Shared.SharedUIManager.Get<UIScoreBox>(DefineEnums.eINGAMEUINAME.eINGAMEUINAME_SCOREBOX).gameObject;
		
        Debug.Log(Shared.SharedIngameManager.KilCountByMonster.Count);
		for (int i = 1; i <= Shared.SharedIngameManager.KilCountByMonster.Count; i++)
        {
			GameObject BoxObj = Instantiate(scoreBox, Contents.transform);
			UIScoreBox Box = BoxObj.GetComponent<UIScoreBox>();
			Box.Open(i);


			Total += Box.Total;
		}
        TotalCount.text = Total.ToString();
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
		UnityEngine.SceneManagement.SceneManager.LoadScene("LobbyScene");
	}
}
