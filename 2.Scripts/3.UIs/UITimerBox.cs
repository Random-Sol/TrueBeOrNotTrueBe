using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UITimerBox : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI TimeSecText;
    [SerializeField] TextMeshProUGUI TimeMSecText;


    public void CloseBox()
    {
        gameObject.SetActive(false);
    }

    public void OpenBox(float _Time)
    {
        gameObject.SetActive(true);

        SetTimer(_Time);
    }

    public void SetTimer(float _Time)
    {
        //_txtSec.text = //초
        //_txtMSec.text = //백분초

        int stime = (int)_Time;
        int mstime = (int)((_Time - stime) * 100);


        TimeSecText.text = stime.ToString();
        TimeMSecText.text = (mstime < 10) ? "0" + mstime.ToString() : mstime.ToString();

    }
}
