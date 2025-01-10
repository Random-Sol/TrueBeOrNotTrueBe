using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemInfoWindow : MonoBehaviour
{
    [SerializeField] Text ItemNameText;
    [SerializeField] Text ItemInfoText;

    private void Start()
    {
        HideItemInfo();
    }

    public void ShowItemInfo(int itemIndex)
    {
        TableItemInfo.Info itemInfo = Shared.SharedTableManager.ItemInfo.Get(itemIndex);
        if (itemInfo != null)
        {
            ItemNameText.text = itemInfo.ItemName;
            ItemInfoText.text = itemInfo.Description;
            gameObject.SetActive(true);
        }
    }

    public void HideItemInfo()
    {
        ItemNameText.text = string.Empty;
        ItemInfoText.text = string.Empty;
        gameObject.SetActive(false);
    }
}
