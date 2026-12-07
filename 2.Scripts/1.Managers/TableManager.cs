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
    public TalbeWeaponPrefab WeaponItemInfo = new TalbeWeaponPrefab();
    public TableItemInfo ItemInfo = new TableItemInfo();
    public TableConsumptionItemInfo ConsumptionItemInfo = new TableConsumptionItemInfo();
    public TableETCItemInfo ETCItemInfo = new TableETCItemInfo();
    public TableQuestInfo QuestInfo = new TableQuestInfo();
    public TableTIPMessageInfo TIPMessageInfo = new TableTIPMessageInfo();
    public void Init()
    {
#if UNITY_EDITOR
        Character.Init_CSV("Character", 1, 0);
        LevelUp.Init_CSV("LevelUp", 1, 0);
        MonsterInfo.Init_CSV("MonsterInfo", 1, 0);
        ResEffect.Init_CSV("ResEffect", 1, 0);
        UIPrefab.Init_CSV("UIPrefab", 1, 0);
        StageInfo.Init_CSV("StageInfo", 1, 0);
        WeaponItemInfo.Init_CSV("WeaponItemInfo", 1, 0);
        ItemInfo.Init_CSV("ItemInfo", 1, 0);
        ConsumptionItemInfo.Init_CSV("ConsumptionItemInfo", 1, 0);
        ETCItemInfo.Init_CSV("ETCItemInfo", 1, 0);
        QuestInfo.Init_CSV("QuestInfo", 1, 0);
        TIPMessageInfo.Init_CSV("TIPMessageInfo", 1, 0);
#else
        Character.Init_CSV("Character", 1, 0);
        LevelUp.Init_CSV("LevelUp", 1, 0);
        MonsterInfo.Init_CSV("MonsterInfo", 1, 0);
        ResEffect.Init_CSV("ResEffect", 1, 0);
        UIPrefab.Init_CSV("UIPrefab", 1, 0);
        StageInfo.Init_CSV("StageInfo", 1, 0);
        WeaponItemInfo.Init_CSV("WeaponItemInfo", 1, 0);
        ItemInfo.Init_CSV("ItemInfo", 1, 0);
        ConsumptionItemInfo.Init_CSV("ConsumptionItemInfo", 1, 0);
        ETCItemInfo.Init_CSV("ETCItemInfo", 1, 0);
        QuestInfo.Init_CSV("QuestInfo", 1, 0);
        TIPMessageInfo.Init_CSV("TIPMessageInfo", 1, 0);
#endif
    }

    public void Save()
    {
        Character.Save_Binary("Character");

#if UNITY_EDITOR
        AssetDatabase.Refresh();
#endif
    }
}
