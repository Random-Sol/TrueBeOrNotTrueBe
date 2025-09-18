using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIPopupFactory : UIFactory
{
    private Transform UIContainer;
    private Queue<GameObject> PopupPool;
    private GameObject PopupObj;
    private CharacterBase Charbase;

    public UIPopupFactory(Transform UIContainerTransFoam, CharacterBase Character)
    {
        UIContainer = UIContainerTransFoam;
        PopupPool = new Queue<GameObject>();
        Charbase = Character;
    }

    public override void SetObject(GameObject _Obj, int _Index, int _Count = 1, Transform _Parent = null)
    {
        if (!PrefabReferences.ContainsKey(_Index))
        {
            PrefabReferences[_Index] = _Obj;
        }

        string objName = _Obj.name;

        if (!ObjectPools.ContainsKey(objName))
        {
            ObjectPools[objName] = new List<GameObject>();
        }
        //if (_Parent != FactoryParent)
        //    FactoryParent = _Parent;
        RectTransform rect = _Parent.gameObject.GetComponent<RectTransform>();


        for (int i = 0; i < _Count; i++)
        {
            RectTransform parentTransform = rect ?? FactoryParent;
            GameObject newObj = Object.Instantiate(_Obj, parentTransform);
            newObj.name = objName;
            newObj.SetActive(false);
            ObjectPools[objName].Add(newObj);
            PopupObj = _Obj;
            if (Charbase == Shared.SharedIngameManager.PlayerObj)
            {
                Vector3 pos = new Vector3(0.001f, 0.001f, 0.001f);
                newObj.gameObject.transform.localScale = pos;
                newObj.transform.localPosition = Vector3.up * 0.4f;
            }
            PopupPool.Enqueue(newObj);
        }
    }

    public override GameObject GetObject(string _Name, int _Index)
    {
        if (PopupPool.Count > 0)
        {
            GameObject popup = PopupPool.Dequeue();
            popup.SetActive(true);
            return popup;
        }
        else
        {
            string objName = PopupObj.name;
            RectTransform rect = UIContainer.gameObject.GetComponent<RectTransform>();
            RectTransform parentTransform = rect;
            GameObject newObj = Object.Instantiate(PopupObj, parentTransform);
            newObj.name = objName;
            ObjectPools[objName].Add(newObj);
            if (Charbase == Shared.SharedIngameManager.PlayerObj)
            {
                Vector3 pos = new Vector3(0.001f, 0.001f, 0.001f);
                newObj.gameObject.transform.localScale = pos;
            }
            PopupPool.Enqueue(newObj);
            return newObj;
        }    

    }

    public override void ReturnToPool(GameObject obj)
    {
        base.ReturnToPool(obj);
        PopupPool.Enqueue(obj);
    }
}
