using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DefineEnums;
using UnityEngine.UI;

public class KillCountingBox : MonoBehaviour
{
    Dictionary<INSECTTYPE, KillInfoBar> KillInfos;
    ScrollRect ViewRect;
    float _offsetY;

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void Open()
    {
        int count = 0;
        VerticalLayoutGroup verticalLayoutGroup;
        Vector2 infoBarSize = Vector2.zero;
        GameObject barPrefab = Shared.SharedResourcePoolManager.GetPrefabUIFromType(UITYPE.UITYPE_KillInfoBar);
        ViewRect = transform.GetChild(0).GetComponent<ScrollRect>();
        RectTransform rectTrf = ViewRect.GetComponent<RectTransform>();
        verticalLayoutGroup = ViewRect.content.GetComponent<VerticalLayoutGroup>();
        _offsetY = verticalLayoutGroup.spacing;

        KillInfos = new Dictionary<INSECTTYPE, KillInfoBar>();


        GameObject go = Instantiate(barPrefab, ViewRect.content);
        KillInfoBar infobar = go.GetComponent<KillInfoBar>();
        infobar.InitData(Shared.SharedResourcePoolManager.GetIconFromType(INSECTTYPE.INSECTTYPE_YellowSpider));
        KillInfos.Add(INSECTTYPE.INSECTTYPE_YellowSpider, infobar);
        infoBarSize = infobar.GetComponent<RectTransform>().sizeDelta;
        count++;

        float sizeY = ((infoBarSize.y + _offsetY) * count) + _offsetY;
        rectTrf.sizeDelta = new Vector2(rectTrf.sizeDelta.x, sizeY);
    }

    public void SetCounting(INSECTTYPE _Type, int _Count)
    {
        if (KillInfos.ContainsKey(_Type))
        {
            KillInfos[_Type].SetCounting(_Count);
        }
    }
}
