using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIFactory : ObjFatory
{
    protected RectTransform FactoryParent { get; set; }

    protected Dictionary<string, List<GameObject>> ObjectPools = new Dictionary<string, List<GameObject>>();
    protected Dictionary<int, GameObject> PrefabReferences = new Dictionary<int, GameObject>(); // 프리팹 참조 저장용 딕셔너리

    public override GameObject CreateObj(int _CharIndex, string _Name, int _Count = 1)
    {
        GameObject obj = GetObject(_Name, _CharIndex);

        if (obj == null)
        {
            if (PrefabReferences.TryGetValue(_CharIndex, out GameObject prefab))
            {
                SetObject(prefab, _CharIndex, _Count);
                obj = GetObject(_Name, _CharIndex);
            }
        }

        return obj;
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
        }
    }

    public override GameObject GetObject(string _Name, int _Index)
    {
        // 풀이 존재하는지 확인
        if (!ObjectPools.ContainsKey(_Name))
            return null;

        // 비활성화된 오브젝트 찾기
        List<GameObject> pool = ObjectPools[_Name];
        foreach (GameObject obj in pool)
        {
            if (!obj.activeSelf)
            {
                obj.SetActive(true);
                return obj;
            }
        }

        // 모든 오브젝트가 사용 중이면 새로 생성
        if (PrefabReferences.TryGetValue(_Index, out GameObject prefab))
        {
            GameObject newObj = Object.Instantiate(prefab, FactoryParent);
            newObj.name = _Name;
            newObj.SetActive(true);
            pool.Add(newObj);
            return newObj;
        }

        return null;
    }

    // 오브젝트 풀로 반환
    public virtual void ReturnToPool(GameObject obj)
    {
        if (obj != null)
        {
            obj.SetActive(false);
        }
    }
}
