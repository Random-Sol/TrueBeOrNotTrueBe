using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public static class Shared
{
    public static EnemySpawnFactory EnemySpawnFactory;
    public static IngameManager IngameManager;
    public static ResPoolManager ResPoolManager;
    public static UIManager UIManager;
    public static GameTableManager GameTableManager;
    public static SoundManager SoundManager;
    public static TableDataBase TableDataBase;
    public static TableManager TableManager;

    public static ResPoolManager SharedResPoolManager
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

    public static EnemySpawnFactory SharedEnemySpawnFactory
    {
        get { return EnemySpawnFactory; }
    }

    public static GameTableManager SharedGameTableManager
    {
        get { return GameTableManager; }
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
}
