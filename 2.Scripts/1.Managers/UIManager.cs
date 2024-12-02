using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{

    Dictionary<InGameUIName, object> UiList;
    Transform Root;
    Canvas MainFrame;
    Camera UiCamera;

    bool Paused;

    public bool IsPaused { get { return Paused; } set { Paused = value;  } }

    public Camera UiCam { get { return UiCamera; } }

    void Awake()
    {
        if (Shared.UIManager == null)
            Shared.UIManager = this;

        DontDestroyOnLoad(this.gameObject);
        UiList = new Dictionary<InGameUIName, object>();
    }

    void Start()
    {
    }

    public void InitScene(/*SceneName Scene*/)
    {
        GameObject go = GameObject.FindGameObjectWithTag("UIRoot");
        if (go == null)
        {
            Debug.Log("UIRoot가 없습니다.");
        }
        else
        {
            Root = go.transform;
        }
        go = GameObject.FindGameObjectWithTag("UICamera");
        if (go == null)
        {
            Debug.Log("UICamera가 없습니다.");

        }
        else
        {
            UiCamera = go.GetComponent<Camera>();
        }
        GameObject prefab = Shared.ResPoolManager.GetUIPreFab(InGameUIName.UIInGameMain.ToString()); ;
        go = Instantiate(prefab, Root);
        MainFrame = go.GetComponent<Canvas>();
        MainFrame.worldCamera = UiCamera; // 이래야지 카메라가 저쪾으로 날라가게 되어있다.
    }

    public T Get<T>(InGameUIName _Type)
    {
        //임시

        //_root = GameObject.FindGameObjectWithTag("TitleMainUIFrame").transform;
        //_root = GameObject.FindGameObjectWithTag("IngameMainUIFrame").transform;
        //=====

        if (!UiList.ContainsKey(_Type))
        {
            GameObject prefab = Shared.ResPoolManager.GetUIPreFab(_Type.ToString());
            GameObject go = null;
            if (_Type > InGameUIName.window)
            {
                go = Instantiate(prefab, Root);
            }
            else
            {
                go = Instantiate(prefab, MainFrame.transform);
            }
            go.SetActive(false);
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