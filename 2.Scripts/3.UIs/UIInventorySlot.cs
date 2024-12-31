using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIInventorySlot : MonoBehaviour
{
    public Image IconImage;
    public Text AmountText;
    private Button SlotButton;
    public int ItemAmount { get; private set; } = 0;
    public int CurrentItemIndex { get; private set; } = -1; // 외부에서 읽기는 가능하지만 수정은 불가능

    private void Awake()
    {
        //SlotButton = GetComponent<Button>();
        //SlotButton.onClick.AddListener(OnSlotClicked);
    }

    private void OnSlotClicked()
    {
        if (CurrentItemIndex != -1)
        {
            // 슬롯 클릭 시 처리할 내용
            Debug.Log($"Clicked item: {Shared.SharedTableManager.ItemInfo.Get(CurrentItemIndex).ItemName}");
        }
    }

    public void SetItem(int _ItemIndex, int _Amount = 1)
    {
        CurrentItemIndex = _ItemIndex;
        ItemAmount = _Amount;

        if (_ItemIndex != -1)
        {
            var itemData = Shared.SharedTableManager.ItemInfo.Get(_ItemIndex);
            IconImage.sprite = Shared.SceneManager.GetSpriteAtlas("ItemAtlas", itemData.IconName);
            IconImage.enabled = true;
            AmountText.text = itemData.IsStackable ? _Amount.ToString() : "";
            AmountText.enabled = itemData.IsStackable;
        }
        else
        {
            Clear();
        }
    }

    public void Clear()
    {
        CurrentItemIndex = -1;
        ItemAmount = 0;
        IconImage.sprite = null;
        IconImage.enabled = false;
        AmountText.enabled = false;
    }
}
