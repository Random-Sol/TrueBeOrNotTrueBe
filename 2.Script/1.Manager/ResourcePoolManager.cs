using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DefineEnums;

public class ResourcePoolManager : MonoBehaviour
{
    [Header("간단한 게임 리소스")]
    [SerializeField] Sprite[] SPRITEICON;
    [SerializeField] Sprite[] SPRITEIMAGEMAP;

    Dictionary<INSECTTYPE, GameObject> PrefebBugList;
    Dictionary<UITYPE, GameObject> PrefabUIlist;

    void Awake()
    {
        Shared.ResourcePoolManager = this;
        LoadPool();
    }

    void Start()
    {
       
    }


    public void LoadPool()
    {
        PrefebBugList = new Dictionary<INSECTTYPE, GameObject>();

        int cnt = (int)INSECTTYPE.INSECTTYPE_Max_Count;
        string path = "Bugs/";
        for (int i = 0; i < cnt; i++)
        {
            INSECTTYPE type = (INSECTTYPE)i;
            GameObject go = Resources.Load(path  + type.ToString()) as GameObject;
            PrefebBugList.Add(type, go);
        }

        PrefabUIlist = new Dictionary<UITYPE, GameObject>();
        cnt = (int)UITYPE.UITYPE_Max_Count;
        path = "UIs/";
        for (int i = 0; i < cnt; i++)
        {
            UITYPE type = (UITYPE)i;
            GameObject go = Resources.Load(path + type.ToString()) as GameObject;

            PrefabUIlist.Add(type, go);
        }
    }
    public GameObject GetPrefabBugFromType(INSECTTYPE _Type)
    {
        if (!PrefebBugList.ContainsKey(_Type))
        {
            return null;
        }
        return PrefebBugList[_Type];

    }

    public GameObject GetPrefabUIFromType(UITYPE _Type)
    {
        if (!PrefabUIlist.ContainsKey(_Type))
        {
            return null;
        }

        return PrefabUIlist[_Type];
    }

    public Sprite GetIconFromType(INSECTTYPE type)
    {
        int index = (int)type;
        if (index >= SPRITEICON.Length)
        {
            return null;
        }

        return SPRITEICON[index];
    }

}
