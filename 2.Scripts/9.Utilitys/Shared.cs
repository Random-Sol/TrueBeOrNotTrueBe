using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public static class Shared
{
    public static EnemyFactoryManager EnemyFactoryManager;
    public static IngameManager IngameManager;
    public static ResPoolManager ResPoolManager;
    public static UIManager UIManager;
    public static SoundManager SoundManager;
    public static TableDataBase TableDataBase;
    public static TableManager TableManager;
    public static PhotonMgr PhotonMgr;
    public static SceneManager SceneManager;
    public static InventoryManager InventoryManager;
    //
    public static ActionCamaraObj ActionCamaraObj;

    public static ActionCamaraObj SharedActionCamaraObj
    {
        get { return ActionCamaraObj; }
    }

    //
    public static PhotonMgr SharedPhotonMgr
    {
        get { return PhotonMgr; }
    }

    public static ResPoolManager SharedResPoolManager  // ΩÃ±€≈Ê Unity Ver
    {
        get { return ResPoolManager; }
    }

    public static IngameManager SharedIngameManager
    {
        get { return IngameManager; }
    }

    public static UIManager SharedUIManager
    {
        get { return UIManager; }
    }

    public static EnemyFactoryManager SharedEnemyFactoryManager
    {
        get { return EnemyFactoryManager; }
    }

    public static SoundManager SharedSoundManager
    {
        get { return SoundManager; }
    }

    public static TableDataBase SharedTableDataBase
    {
        get { return TableDataBase; }
    }
    public static TableManager SharedTableManager
    {
        get { return TableManager; }
    }
    public static SceneManager SharedSceneManager
    {
        get { return SceneManager; }
    }
    public static InventoryManager SharedInventoryManager
    {
        get { return InventoryManager; }
    }
}
