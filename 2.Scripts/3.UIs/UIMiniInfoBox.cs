using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIMiniInfoBox : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI Textname;
    [SerializeField] TextMeshProUGUI TextAtt;
    [SerializeField] TextMeshProUGUI TextDef;
    [SerializeField] Slider HpBar;
    [SerializeField] Slider XpBar;
    [SerializeField] Slider ATTGuage;

    float OneBulletCost;

    public void CloseBox()
    {
        gameObject.SetActive(false);
    }

    public void OpenBox(Player _PC)
    {
        gameObject.SetActive(true);

        Textname.text = _PC.MyName;
        TextAtt.text = _PC.FinishedDamage.ToString();
        TextDef.text = _PC.FinishedDefence.ToString();
        HpBar.value = _PC.HpRate;
        XpBar.value = _PC.XpRate;
        OneBulletCost = 0.1f;
    }

    public void SetHpRate(float _Rate)
    {
        HpBar.value = _Rate;
    }

    public void SetXpRate (float _Rate)
    {
        XpBar.value = _Rate;
    }


    public void SetAttackGauge(float _Rate)
    {
        float rate = (OneBulletCost * _Rate);
        ATTGuage.value = rate;
    }
}
