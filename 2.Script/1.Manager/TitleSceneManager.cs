using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DefineEnums;

public class TitleSceneManager : MonoBehaviour
{

    void Awake()
    {
        Shared.TitleSceneManager = this;
        DontDestroyOnLoad(this);
    }

    void Start()
    {
        //
        Initialize();
        //
    }

    public void Initialize()
    {
        Shared.SharedUIManager.Get<TitleBox>(UITYPE.UITYPE_TitleBox).Open();
    }

    public void StartGame()
    {
        Shared.SharedSceneControlManager.StartIngameScene();
    }

    

}
