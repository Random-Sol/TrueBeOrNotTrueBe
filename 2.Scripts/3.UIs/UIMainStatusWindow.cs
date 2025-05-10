using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro; // TextMeshPro 사용할려면
using DefineEnums;

public class UIMainStatusWindow : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI TextName; // TextMeshProUGUI로 하는게 제일 정확
    [SerializeField] Slider HpBar;

    Text PlayerName;
    Canvas MyCanvas;
    float PassTime;
	void Update()  
    {
        if (Shared.SharedIngameManager.AIPlayerObj == null)
        {
            return;
        }
		if (this.gameObject.tag != "Player")
			transform.LookAt(MyCanvas.worldCamera.transform);
        if (gameObject.activeSelf  == true)
        {
            PassTime += Time.deltaTime;
            HpBar.gameObject.transform.rotation = Shared.IngameManager.PlayerObj.ActionCamaraObject.transform.rotation;
			if (PassTime >= DefineUtility._visibleTime)
            {
                gameObject.SetActive(false);
            }
        }
    }




    public void InitData(string _Name, float _Rate = 1)
    {
        MyCanvas = GetComponent<Canvas>();
        if (this.gameObject.tag == "Player")
        {
            PlayerName = GetComponentInChildren<Text>();
            PlayerName.text = _Name;
        }
        else
            TextName.text = _Name;
  
        HpBar.value = _Rate;
        MyCanvas.worldCamera = Camera.main;
    }

    public void WindowVisible(bool _IsOn)
    {
        gameObject.SetActive(_IsOn);
    }

    public void SetRate(float _Rate)
    {
        HpBar.value = _Rate;

        PassTime = 0;
        WindowVisible(true);
    }


}
// 카메라는 뷰포트위치에 그린다. (백버퍼)백버퍼도 텍스쳐이다. 
// 텍스쳐를 쓰는건 Raw이미지 밖에 없다. SNS랑 연동되는게임같은거에도 사용된다. 이미지를 연동해서 다운받는경우 RAW이미지를 텍스쳐로 다운받아 사용하기도한다. 
// 아틀라스만들때 패킹에 에로우 로테이션이랑 타이트패킹 해제해야한다.

