using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class InventoryFilterManager : MonoBehaviour
{
    [SerializeField] List<FilterButtonInfo> FilterButtons = new List<FilterButtonInfo>();

    private void Start()
    {
        InitializeFilterButtons();
    }

    private void InitializeFilterButtons()
    {
        
        Button[] buttons = GetComponentsInChildren<Button>(); // 버튼들을 찾아서 FilterButtonInfo 객체 생성
        if (buttons == null || buttons.Length == 0)
        {
            Debug.LogError("No filter buttons found!");
            return;
        }

        foreach (Button btn in buttons)
        {
            if (btn == null) 
                continue;

            FilterButtonInfo buttonInfo = new FilterButtonInfo(btn, FilterButtons.Count);
            FilterButtons.Add(buttonInfo);

            btn.onClick.AddListener(() => OnFilterButtonClicked(buttonInfo));
        }
    }

    private void OnFilterButtonClicked(FilterButtonInfo buttonInfo)
    {
        Shared.SharedInventory.FilterItems(buttonInfo.FilterType);
        OnFilterSelected(buttonInfo.Button);
    }

    private void OnFilterSelected(Button _SelectedButton)
    {
        foreach (var buttonInfo in FilterButtons)
        {
            buttonInfo.Button.interactable = (buttonInfo.Button != _SelectedButton);
        }
    }
}
