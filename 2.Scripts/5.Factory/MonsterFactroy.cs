using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterFactroy : ObjFatory
{
    public Monster MonsterObj;
    public AIMonster AIMonsterObj;
    public GameObject MonsterGameObj;
    public List<Vector3> WayPointList;
    public eROAMMINGTYPE RoammingType;
    public int Startindex;

    public override GameObject CreateObj(string _Type)
    {
        eMONSTERTYPE type = eMONSTERTYPE.eMONSTERTYPE_ZOMBIE1;
        switch (type)
        {
            case eMONSTERTYPE.eMONSTERTYPE_ZOMBIE1:
                GameObject prefab = Shared.ResPoolManager.GetCharPrefab(Shared.SharedTableManager.MonsterInfo.Get((int)eMONSTERTYPE.eMONSTERTYPE_ZOMBIE1).PrefabName);

                Startindex = StartingPoint();
                MonsterGameObj = Object.Instantiate(prefab, WayPointList[Startindex], Quaternion.identity);

                MonsterObj = MonsterGameObj.GetComponent<Monster>();
                break;
        }

        return MonsterGameObj;
    }

    int StartingPoint()
    {
        int index = 0;
        switch (RoammingType)
        {
            case eROAMMINGTYPE.eROAMMINGTYPE_RANDOMINDEX:
                index = Random.Range(0, WayPointList.Count);
                break;
            default:
                index = 0;
                break;
        }
        return index;
    }

}
