using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;

public class UIManager : MonoBehaviour
{

	private Dictionary<eINGAMEUINAME, object> UiList;
	private Transform Root;
	private Camera UiCamera;

	public Canvas MainFrame { get; set; }

    bool Paused;

    public bool IsPaused { get { return Paused; } set { Paused = value;  } }
	public UIFactory UIFactoryObj { get; private set; }

    public Camera UiCam { get { return UiCamera; } }

    public JoystickBase Joystick;

    void Awake()
    {
        if (Shared.UIManager == null)
            Shared.UIManager = this;

        DontDestroyOnLoad(this.gameObject);
        UiList = new Dictionary<eINGAMEUINAME, object>();
		UIFactoryObj = new UIFactory();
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

        
    }

    public void SetInitInGameUI()
    {
        GameObject prefab = Shared.ResPoolManager.GetUIPreFab(eINGAMEUINAME.eINGAMEUINAME_UIINGAMEMAIN.ToString().Replace("eINGAMEUINAME_", ""));
        GameObject go = Instantiate(prefab, Root);
        MainFrame = go.GetComponent<Canvas>();
        MainFrame.worldCamera = UiCamera; // 이래야지 카메라가 저쪾으로 날라가게 되어있다.

        //
        prefab = Shared.ResPoolManager.GetUIPreFab(eINGAMEUINAME.eINGAMEUINAME_JOYSTICKCONTROLLER.ToString().Replace("eINGAMEUINAME_", ""));
        go = Instantiate(prefab, Root.GetChild(0));
        Joystick = go.GetComponent<JoystickBase>();
        //
    }

    public T Get<T>(eINGAMEUINAME _Type)
    {
        //임시

        //_root = GameObject.FindGameObjectWithTag("TitleMainUIFrame").transform;
        //_root = GameObject.FindGameObjectWithTag("IngameMainUIFrame").transform;
        //=====

        if (!UiList.ContainsKey(_Type))
        {
            GameObject prefab = Shared.ResPoolManager.GetUIPreFab(_Type.ToString().Replace("eINGAMEUINAME_", ""));
            GameObject go = null;
            if (_Type > eINGAMEUINAME.eINGAMEUINAME_WINDOW)
            {
                go = Instantiate(prefab, Root);
            }
            else if(MainFrame.transform == null)
            {
                go = Instantiate(prefab);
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