using System.Collections;
using System.Collections.Generic;
using DefineEnums;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public Transform ItemRoot { get; private set; }
    public Transform InventoryRoot { get; private set; }
    public Transform DroppedItemRoot { get; private set; }
    public ItemObject ItemFactory { get; private set; }

    private void Awake()
    {
        DontDestroyOnLoad(this);    
    }
    public void Initialize()
    {
        // 루트 오브젝트들 생성
        if (ItemRoot == null)
            ItemRoot = new GameObject("ItemRoot").transform;
        if (InventoryRoot == null)
            InventoryRoot = new GameObject("InventoryRoot").transform;
        if (DroppedItemRoot == null)
            DroppedItemRoot = new GameObject("DroppedItemRoot").transform;

        ItemRoot.SetParent(transform); // IngameManager의 자식으로 설정
        InventoryRoot.SetParent(transform);
        DroppedItemRoot.SetParent(transform);

        ItemRoot.gameObject.SetActive(true); // 초기 상태 설정
        InventoryRoot.gameObject.SetActive(true);
        DroppedItemRoot.gameObject.SetActive(true);

        ItemFactory = new ItemObject();

        ClearAllItems();
    }

    private void ClearAllItems() // 기존에 있던 아이템들 정리
    {
        
        foreach (Transform child in ItemRoot)
            Destroy(child.gameObject);
        foreach (Transform child in InventoryRoot)
            Destroy(child.gameObject);
        foreach (Transform child in DroppedItemRoot)
            Destroy(child.gameObject);
    }

    public void DropItem(eMONSTERTYPE _MonsterType, Transform _MonsterTransform)
    {
        GameObject Obj = ItemFactory.CreateObj(Shared.SharedTableManager.ItemInfo.Get(201).Idx, "Coin");
    }
}
