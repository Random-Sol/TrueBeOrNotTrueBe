using DefineEnums;
using ExitGames.Client.Photon;
using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR;


public class UIInventorySlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerClickHandler
{
    [SerializeField] private Image IconImage;
    [SerializeField] private Text ItemNameText;
    [SerializeField] private Text ItemAmountText;
    [SerializeField] private RectTransform RectTransform;
    [SerializeField] private CanvasGroup CanvasGroup;
    [SerializeField] private GridLayoutGroup ParentGroup;  // Content의 GridLayoutGroup
    [SerializeField] private RectTransform DragArea;      // Content의 RectTransform
    
    private Canvas Canvas;
    public int ItemAmount { get; private set; } = 0;
    public int CurrentItemIndex { get; private set; } = -1; // 외부에서 읽기는 가능하지만 수정은 불가능
    public int SlotIndex { get; private set; }

    private void Start()
    {
        Canvas = Shared.SharedUIManager.MainFrame;
        ParentGroup = transform.parent.GetComponent<GridLayoutGroup>();
        DragArea = transform.parent.GetComponent<RectTransform>();
        SlotIndex = transform.GetSiblingIndex();
    }

    public void OnBeginDrag(PointerEventData _EventData)// 드래그 시작
    {
        if (CurrentItemIndex == -1) 
            return;
        UIInventorySlot dragSlot = Shared.SharedInventory.GetDragSlot();
        if (dragSlot != null)
        {
            dragSlot.gameObject.SetActive(true);
            dragSlot.SetItem(CurrentItemIndex, ItemAmount);
            Vector3 position = _EventData.position;
            position.z = 0;
            dragSlot.RectTransform.anchoredPosition = position;
            //dragSlot.transform.position = position; // z값이 자동으로 14400으로설정됨 그래서 추가
            dragSlot.CanvasGroup.alpha = 0.6f;
            dragSlot.CanvasGroup.blocksRaycasts = false;
        }
        CanvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData _EventData) // 드래그중
    {
        if (CurrentItemIndex == -1) 
            return;
        UIInventorySlot dragSlot = Shared.SharedInventory.GetDragSlot();
        if (dragSlot != null && dragSlot.gameObject.activeSelf)
        {
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(DragArea, _EventData.position, _EventData.pressEventCamera, out localPoint); // DragArea Content 내로 위치 제한

            localPoint.x = Mathf.Clamp(localPoint.x, 0, DragArea.rect.width);
            localPoint.y = Mathf.Clamp(localPoint.y, -DragArea.rect.height, 0);

            dragSlot.RectTransform.anchoredPosition = localPoint;
        }
    }
    

    public void OnEndDrag(PointerEventData _EventData) // 끝날때
    {
        UIInventorySlot dragSlot = Shared.SharedInventory.GetDragSlot();
        if (dragSlot != null)
        {
            dragSlot.gameObject.SetActive(false);
            dragSlot.Clear();
        }
        CanvasGroup.blocksRaycasts = true;
    }

    public void OnDrop(PointerEventData _EventData) // 놓을때
    {
        UIInventorySlot fromSlot = _EventData.pointerDrag?.GetComponent<UIInventorySlot>();
        if (fromSlot != null && fromSlot != this)
        {
            SwapItems(fromSlot);

            ParentGroup.SetLayoutVertical();
            ParentGroup.SetLayoutHorizontal();
        }
    }
    
    public void SetItem(int _ItemIndex, int _Amount = 1)
    {
        CurrentItemIndex = _ItemIndex;
        ItemAmount = _Amount;

        if (_ItemIndex != -1)
        {
            TableItemInfo.Info itemData = Shared.SharedTableManager.ItemInfo.Get(_ItemIndex);
            IconImage.sprite = Shared.SceneManager.GetSpriteAtlas("ItemAtlas", itemData.IconName);
            IconImage.enabled = true;
            ItemNameText.text =  itemData.ItemName;
            Debug.Log(itemData.IsStackable);
            if (itemData.IsStackable) // 스택 가능한 아이템인 경우 수량 표시
            {
                ItemAmountText.gameObject.SetActive(true);
                ItemAmountText.text = ItemAmount.ToString();
            }
            else
            {
                ItemAmountText.gameObject.SetActive(false);
            }
        }
        else
        {
            Clear();
        }
    }

    public void UpdateSlotCount()
    {
        if (CurrentItemIndex == -1)
            return;

        ItemAmount--;

        TableItemInfo.Info itemData = Shared.SharedTableManager.ItemInfo.Get(CurrentItemIndex);

        if (ItemAmount <= 0)
        {
            Clear();
            Shared.SharedInventory.UpdateSlotData(SlotIndex, -1, 0);
        }
        else
        {
            if (itemData.IsStackable)
            {
                ItemAmountText.text = ItemAmount.ToString();
            }
            Shared.SharedInventory.UpdateSlotData(SlotIndex, CurrentItemIndex, ItemAmount);
        }
    }

    public void Clear()
    {
        CurrentItemIndex = -1;
        ItemAmount = 0;
        IconImage.sprite = null;
        IconImage.enabled = false;
        ItemNameText.text = "Empty";
        ItemAmountText.text = string.Empty;
        ItemAmountText.gameObject.SetActive(false);
    }

    public void SwapItems(UIInventorySlot _OtherSlot)
    {
        if (_OtherSlot != null)
        {
            int fromIndex = SlotIndex;
            int toIndex = _OtherSlot.SlotIndex;

            int tempIndex = CurrentItemIndex;
            int tempAmount = ItemAmount;

            SetItem(_OtherSlot.CurrentItemIndex, _OtherSlot.ItemAmount);
            _OtherSlot.SetItem(tempIndex, tempAmount);

            Shared.SharedInventory.UpdateSlotData(fromIndex, CurrentItemIndex, ItemAmount);
            Shared.SharedInventory.UpdateSlotData(toIndex, _OtherSlot.CurrentItemIndex, _OtherSlot.ItemAmount);
        }
    }

    public void OnPointerClick(PointerEventData _EventData)
    {
        if (_EventData == null || CurrentItemIndex == -1)
        {
            Shared.SharedInventory.CloseContextMenu();
            return;
        }

        if (_EventData.button == PointerEventData.InputButton.Left)
        {
            Vector2 position = _EventData.position;
            Shared.SharedInventory.ShowContextMenu(position, this);
        }
        else
        {
            Shared.SharedInventory.CloseContextMenu();
        }
    }


}
// GetSiblingIndex()는 Transform 컴포넌트의 메서드로 현재 게임 오브젝트의 형제(같은 부모를 가진 오브젝트들) 중에서 자신의 순서(인덱스)를 반환 0부터 시작
