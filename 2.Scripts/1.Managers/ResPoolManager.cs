using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;
using System;

public class ResPoolManager : MonoBehaviour
{
    Dictionary<RecPrefabType, Dictionary<string, GameObject>> PrefabPool;
    Dictionary<eBGMCLIPNAME, AudioClip> BgmClips;
    Dictionary<eSFXCCLIPNAME, AudioClip> SfxClips;

    void Awake()
    {
        if (Shared.ResPoolManager == null)
            Shared.ResPoolManager = this;

        // 임시
        if (Shared.TableManager == null)
            Shared.TableManager = new TableManager();
        //
        DontDestroyOnLoad(this);
    }

    public void LoadResource(eSCENENAME _Type)
    {
        PrefabPool = new Dictionary<RecPrefabType, Dictionary<string, GameObject>>();
        Shared.SharedTableManager.Init();

        if (_Type == eSCENENAME.eSCENENAME_INGAMESCENE)
        {
            //        // 이펙트 
            //        Dictionary<string, GameObject> effPrefab = new Dictionary<string, GameObject>();
            //        List<string> indexList = Shared.SharedGameTableManager.Get(TableName.ResEffectTable).GetIndexList();
            //        for (int n = 0; n < indexList.Count; n++)
            //        {
            //            //string  effectName0 = Shared.SharedTableManager.Character.Get(n).Idx;
            //            TableBase table = Shared.SharedGameTableManager.Get(TableName.ResEffectTable);
            //            string effectName = table.ToS(indexList[n], ResEffectTable.Index.ResName.ToString()); //테이블베이스에잇음
            //string keyName = table.ToS(indexList[n], ResEffectTable.Index.TypeName.ToString());
            //            GameObject eff = Resources.Load("Effects/" + effectName) as GameObject; //프리펩을 리소스폴더의 Effects파일에서가져오는거임 
            //            effPrefab.Add(keyName, eff);
            //        }
            //        PrefabPool.Add(RecPrefabType.Effect, effPrefab); //딕션어리에추가

            // 이펙트 2
            Dictionary<string, GameObject> effPrefab = new Dictionary<string, GameObject>();
            int indexCount = Shared.SharedTableManager.ResEffect.Dictionary.Count;
            Debug.Log(indexCount);
            for (int n = 1; n < indexCount + 1; n++)
            {
                string effectName = Shared.SharedTableManager.ResEffect.Get(n).ResName;
                string keyName = Shared.SharedTableManager.ResEffect.Get(n).TypeName;
                GameObject eff = Resources.Load("Effects/" + effectName) as GameObject;
                effPrefab.Add(keyName, eff);
            }
            PrefabPool.Add(RecPrefabType.Effect, effPrefab);

            // 케릭터
            //Dictionary<string, GameObject> charPrefab = new Dictionary<string, GameObject>();
            //indexList = Shared.SharedGameTableManager.Get(TableName.CharacterInfoTable).GetIndexList();
            //bool isLoad = false;
            //for (int n = 0; n < indexList.Count; n++)
            //{
            //    GameObject charac = null;
            //    if (!isLoad)
            //    {
            //        charac = Resources.Load("Characters/PlayerObj") as GameObject;
            //        charPrefab.Add("Player", charac);
            //        isLoad = false;
            //    }
            //    TableBase table = Shared.SharedGameTableManager.Get(TableName.CharacterInfoTable);
            //    string charName = table.ToS(indexList[n], CharacterInfoTable.Index.PrefabName.ToString());
            //    charac = Resources.Load("Characters/" + charName) as GameObject;
            //    charPrefab.Add(charName, charac); // 테이블에 빈칸 하나 있어서 오류 잡는데 30분걸림 테이블 확인해야함
            //}
            

            // 케릭터2
            Dictionary<string, GameObject> charPrefab = new Dictionary<string, GameObject>();
            indexCount = Shared.SharedTableManager.MonsterInfo.Dictionary.Count;
            bool isLoad = false; // 한정자 넣어줘야됨 바꾸고
            for (int n = 1; n < indexCount + 1; n++)
            {
                GameObject charac = null;
                if (!isLoad) // 플레이어
                {
                    charac = Resources.Load("Characters/PlayerObj") as GameObject;
                    charPrefab.Add("Player", charac);
                    isLoad = false;
                }
                string charName = Shared.SharedTableManager.MonsterInfo.Get(n).PrefabName; 
                charac = Resources.Load("Characters/" + charName) as GameObject;
                charPrefab.Add(charName, charac); // 테이블에 빈칸 하나 있어서 오류 잡는데 30분걸림 테이블 확인해야함
            }
            PrefabPool.Add(RecPrefabType.Character, charPrefab);

            // UI
            Dictionary<string, GameObject> uiPrefab = new Dictionary<string, GameObject>();
            List<string>indexList = Shared.SharedGameTableManager.Get(TableName.UIPrefabTable).GetIndexList();
            for (int n = 0; n < indexList.Count; n++)
            {
                TableBase table = Shared.SharedGameTableManager.Get(TableName.UIPrefabTable);
                string uiName = table.ToS(indexList[n], UIPrefabTable.Index.PrefabName.ToString());
                GameObject ui = Resources.Load("UIs/" + uiName) as GameObject;
                uiPrefab.Add(uiName, ui);
            }
            PrefabPool.Add(RecPrefabType.UI, uiPrefab);

            // UI2
            Dictionary<string, GameObject> uiPrefab2 = new Dictionary<string, GameObject>();
            indexCount = Shared.SharedTableManager.UIPrefab.Dictionary.Count;
            for (int n = 1; n < indexCount + 1; n++)
            {
                string uiName = Shared.SharedTableManager.UIPrefab.Get(n).PrefabName;
                GameObject ui = Resources.Load("UIs/" + uiName) as GameObject;
                uiPrefab2.Add(uiName, ui);
            }


            // Sound 
            BgmClips = new Dictionary<eBGMCLIPNAME, AudioClip>();
            SfxClips = new Dictionary<eSFXCCLIPNAME, AudioClip>();
            string path = "Sounds/";
            int count = (int)eBGMCLIPNAME.MAX_COUNT;
            for (int n = 0; n < count; n++)
            {
                string fullName = path + "BGMs/" + ((eBGMCLIPNAME)n).ToString();
                AudioClip clip = Resources.Load<AudioClip>(fullName);
                BgmClips.Add((eBGMCLIPNAME)n, clip);
            }

            count = (int)eSFXCCLIPNAME.MAX_COUNT;
            for (int n = 0; n < count; n++)
            {
                string fullName = path + "SFXs/" + ((eSFXCCLIPNAME)n).ToString();
                AudioClip clip = Resources.Load<AudioClip>(fullName);
                SfxClips.Add((eSFXCCLIPNAME)n, clip);
            }
        }
    }

    public GameObject GetEffPrefab(string _Key)
    {
        if (!PrefabPool.ContainsKey(RecPrefabType.Effect))
        {
            return null;
        }

        if (!PrefabPool[RecPrefabType.Effect].ContainsKey(_Key))
        {
            return null;
        }

        return PrefabPool[RecPrefabType.Effect][_Key];
    }
    
    public GameObject GetEffPrefab(EffectType _Type)
    {
        return GetEffPrefab(_Type.ToString());
    }

    public GameObject GetCharPrefab(string _Key)
    {
        if (!PrefabPool.ContainsKey(RecPrefabType.Character))
        {
            return null;
        }
        
        if (!PrefabPool[RecPrefabType.Character].ContainsKey(_Key))
        {
           
            return null;
        }

        return PrefabPool[RecPrefabType.Character][_Key];
    }

    public GameObject GetUIPreFab(string _Key)
    {
        if (!PrefabPool.ContainsKey(RecPrefabType.UI))
        {
            return null;
        }

        if (!PrefabPool[RecPrefabType.UI].ContainsKey(_Key))
        {

            return null;
        }

        return PrefabPool[RecPrefabType.UI][_Key];
    }

    public AudioClip GetBGMClipFromName(eBGMCLIPNAME name)
    {
        if (!BgmClips.ContainsKey(name))
        {
            return null;
        }
        return BgmClips[name];
    }

    public AudioClip GetSFXClipFromName(eSFXCCLIPNAME name)
    {
        if (!SfxClips.ContainsKey(name))
        {
            return null;
        }
        return SfxClips[name];
    }
}
