using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static DefineEnums;

public class KillInfoBar : MonoBehaviour
{
    [SerializeField] Image ICON;
    [SerializeField] Text TXTCOUNTING;

    public void InitData(Sprite icon)
    {
        ICON.sprite = icon;
        //_txtCounting.text = string.Empty;
        SetCounting(0);
    }

    public void SetCounting(int cnt)
    {
        string txt = string.Format("{0}<size=28>kill</size>", cnt);
        TXTCOUNTING.text = txt;
    }
}
