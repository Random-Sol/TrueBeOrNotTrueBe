using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class TableManager
{
    public TableCharacter Character = new TableCharacter();
    public TableLevelUp LevelUp = new TableLevelUp();
    public TableMonsterInfo MonsterInfo = new TableMonsterInfo();
    public TableResEffect ResEffect = new TableResEffect();
    public TableUIPrefab UIPrefab = new TableUIPrefab();
    public TableStageInfo StageInfo = new TableStageInfo();
    public TalbeWeaponPrefab WeaponPrefab = new TalbeWeaponPrefab();
    public TableItemInfo ItemInfo = new TableItemInfo();
    public void Init()
    {
#if UNITY_EDITOR
        Character.Init_CSV("Character", 1, 0);
        LevelUp.Init_CSV("LevelUp", 1, 0);
        MonsterInfo.Init_CSV("MonsterInfo", 1, 0);
        ResEffect.Init_CSV("ResEffect", 1, 0);
        UIPrefab.Init_CSV("UIPrefab", 1, 0);
        StageInfo.Init_CSV("StageInfo", 1, 0);
        WeaponPrefab.Init_CSV("WeaponPrefab", 1, 0);
        ItemInfo.Init_CSV("ItemInfo", 1, 0);
#else
        Character.Init_CSV("Character", 1, 0);
        LevelUp.Init_CSV("LevelUp", 1, 0);
        MonsterInfo.Init_CSV("MonsterInfo", 1, 0);
        ResEffect.Init_CSV("ResEffect", 1, 0);
        UIPrefab.Init_CSV("UIPrefab", 1, 0);
        StageInfo.Init_CSV("StageInfo", 1, 0);
        WeaponPrefab.Init_CSV("WeaponPrefab", 1, 0);
        ItemInfo.Init_CSV("ItemInfo", 1, 0);
#endif
    }

    public void Save()
    {
        //Character.Save_Binary("Character");

#if UNITY_EDITOR
        AssetDatabase.Refresh();
#endif
    }
}
