using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DefineEnums;

public class UIManager : MonoBehaviour
{
    Dictionary<UITYPE, object> UiList;
    Transform Root;

    void Awake()
    {
        Shared.UIManager = this;
        //
        InitScene(Shared.SharedSceneControlManager.CurrentScene);
        //
        UiList = new Dictionary<UITYPE, object>();
    }

    void Start()
    {

    }

    public void InitScene(SCEENETYPE _Scene)
    {
        
        if (_Scene == SCEENETYPE.SCEENETYPE_TitleScene)
        {
            Root = GameObject.FindGameObjectWithTag("TitleMainUIFrame").transform;
        }
        else
        {
            Root = GameObject.FindGameObjectWithTag("InGameMainUIFrame").transform;
        }

        
    }

    public T Get<T>(UITYPE _Type)
    {
        if (!UiList.ContainsKey(_Type))
        {
            GameObject prefab = Shared.SharedResourcePoolManager.GetPrefabUIFromType(_Type);
            GameObject go = null;
            if (_Type < UITYPE.UITYPE_ResultWindow)
            {
                go = Instantiate(prefab, Root);
            }
            else
            {
                go = Instantiate(prefab, transform);
            }
            T ui = go.GetComponent<T>();
            UiList.Add(_Type, ui);
            return ui;
        }
        else
        {
            T ui = (T)UiList[_Type];
            return ui;
        }
    }
}
