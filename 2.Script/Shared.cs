using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DefineEnums;

public static class Shared 
{
    public static InGameManager InGameManager;
    public static ResourcePoolManager ResourcePoolManager;
    public static UIManager UIManager;
    public static TitleSceneManager TitleSceneManager;
    public static SceneControlManager SceneControlManager;

    public static ResourcePoolManager SharedResourcePoolManager
    {
        get { return ResourcePoolManager; }
    }

    public static InGameManager SharedInGameManager
    {
        get { return InGameManager; }
    }

    public static UIManager SharedUIManager
    {
        get { return UIManager; }
    }

    public static TitleSceneManager SharedTitleSceneManager
    {
        get { return TitleSceneManager; }
    }


    public static SceneControlManager SharedSceneControlManager
    {
        get { return SceneControlManager; }
    }
}
