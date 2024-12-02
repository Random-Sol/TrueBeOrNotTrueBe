using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static DefineEnums;

public class SceneControlManager : MonoBehaviour
{
    void Awake()
    {
        Shared.SceneControlManager = this;
        DontDestroyOnLoad(this);
        CurrentScene = SCEENETYPE.SCEENETYPE_TitleScene;
    }

    public SCEENETYPE CurrentScene
    {
        get; set;
    }

    public void StartIngameScene()
    {
        CurrentScene = SCEENETYPE.SCEENETYPE_InGameScene;
        
        SceneManager.LoadScene("InGameScene");

        Shared.SharedUIManager.InitScene(CurrentScene);
    }
}
