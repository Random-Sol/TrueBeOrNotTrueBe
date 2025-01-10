using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class ItemObject : ObjFatory
{
    public class PoolItem { public GameObject gameObject; public ItemInfoBase itemInfo; }

    private Dictionary<eITEMTYPE, List<PoolItem>> ItemPoolDictionary;
    private GameObject ItemSpawnPoint;

    public void Initialize()
    {
        ItemSpawnPoint = GameObject.Find("ItemPosition");
        ItemPoolDictionary = new Dictionary<eITEMTYPE, List<PoolItem>>();

        foreach (eITEMTYPE type in System.Enum.GetValues(typeof(eITEMTYPE)))
        {
            ItemPoolDictionary[type] = new List<PoolItem>();
        }

        for (int i = 0; i < Shared.SharedTableManager.ConsumptionItemInfo.Dictionary.Count; i++)
        {
            int index = i + 1;
            string name = Shared.SharedTableManager.ConsumptionItemInfo.Get(index).ItemName;
            GameObject obj = Shared.SharedResPoolManager.GetConsumptionItemPreFab(name);
            SetObject(obj, index);
        }
        for (int i = 0; i < Shared.SharedTableManager.ETCItemInfo.Dictionary.Count; i++)
        {
            int index = i + 1;
            string name = Shared.SharedTableManager.ETCItemInfo.Get(index).ItemName;
            GameObject obj = Shared.SharedResPoolManager.GetETCItemPreFab(name);
            SetObject(obj, index);
        }
    }

    public override GameObject CreateObj(int _ItemIndex, string _Name, int _Count = 1)
    {
        // 임시 테스트를 위해
        if (ItemPoolDictionary == null)
        {
            ItemPoolDictionary = new Dictionary<eITEMTYPE, List<PoolItem>>();
            ItemSpawnPoint = GameObject.Find("ItemPosition");
        }
        //
        GameObject itemObj = SpawnItemObj(_Name, _ItemIndex);
        if (itemObj == null)
        {
            TableItemInfo.Info itemInfo = Shared.SharedTableManager.ItemInfo.Get(_ItemIndex); // 풀에 없는 경우 새로 생성
            eITEMTYPE type = (eITEMTYPE)itemInfo.ItemType;
            switch (type)
            {
                case eITEMTYPE.eITEMTYPE_CONSUMPTION:
                    itemObj = Shared.SharedResPoolManager.GetConsumptionItemPreFab(_Name);
                    break;
                case eITEMTYPE.eITEMTYPE_ETC:
                    itemObj = Shared.SharedResPoolManager.GetETCItemPreFab(_Name);
                    break;
            }

            if (itemObj != null)
            {
                SetObject(itemObj, _ItemIndex);
                itemObj = SpawnItemObj(_Name, _ItemIndex);
            }
        }
        return itemObj;
    }

    private GameObject SpawnItemObj(string _ItemName, int _Index)
    {
        GameObject item = GetObject(_ItemName, _Index);
        if (item != null)
        {
            item.SetActive(true);
            item.transform.position = ItemSpawnPoint.transform.position; // 스폰 위치 설정
        }
        
        
        return item;
    }

    public override void SetObject(GameObject _Obj, int _Index, int _Count = 1, Transform _Parent = null)
    {
        TableItemInfo.Info itemInfo = Shared.SharedTableManager.ItemInfo.Get(_Index);
        eITEMTYPE itemType = (eITEMTYPE)itemInfo.ItemType;

        if (!ItemPoolDictionary.ContainsKey(itemType))
        {
            ItemPoolDictionary[itemType] = new List<PoolItem>();
        }

        for (int i = 0; i < _Count; i++)
        {
            Transform spawnParent = _Parent != null ? _Parent : ItemSpawnPoint.transform;
            GameObject obj = Object.Instantiate(_Obj, spawnParent);
            obj.transform.SetParent(spawnParent);
            obj.transform.name = itemInfo.ItemName;
            obj.SetActive(false);

            ItemInfoBase item = null;
            switch (itemType)
            {
                case eITEMTYPE.eITEMTYPE_CONSUMPTION:
                    item = new ConsumptionItem();
                    break;
                case eITEMTYPE.eITEMTYPE_WEAPON:
                    item = new WeaponItem();
                    break;
            }

            if (item != null)
            {
                item.SetItemInfo(_Index);
                PoolItem poolItem = new PoolItem { gameObject = obj, itemInfo = item };
                ItemPoolDictionary[itemType].Add(poolItem);
            }
        }
    }

    public override GameObject GetObject(string _Name, int _Index)
    {
        TableItemInfo.Info itemInfo = Shared.SharedTableManager.ItemInfo.Get(_Index);
        eITEMTYPE itemType = (eITEMTYPE)itemInfo.ItemType;

        if (!ItemPoolDictionary.ContainsKey(itemType))
            return null;

        List<PoolItem> itemList = ItemPoolDictionary[itemType];
        int Count = itemList.Count;

        for (int i = 0; i < Count; i++)
        {
            if (_Name != itemList[i].gameObject.name)
                continue;

            GameObject obj = itemList[i].gameObject;
            if (!obj.activeSelf)
                return obj;

            if (i == Count - 1)
            {
                SetObject(obj, _Index);
                return ItemPoolDictionary[itemType][Count].gameObject;
            }
        }
        return null;
    }
}

