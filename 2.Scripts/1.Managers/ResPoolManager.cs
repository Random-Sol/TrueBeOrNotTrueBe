using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;
using System;

public class ResPoolManager : MonoBehaviour
{
    Dictionary<eRESPREFABTYPE, Dictionary<string, GameObject>> PrefabPool;
    Dictionary<eBGMCLIPNAME, AudioClip> BgmClips;
    Dictionary<eSFXCCLIPNAME, AudioClip> SfxClips;
    List<string> TipTextList = new List<string>();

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
        PrefabPool = new Dictionary<eRESPREFABTYPE, Dictionary<string, GameObject>>();
        Shared.SharedTableManager.Init();
        //SettingTipMessages();

        if (_Type == eSCENENAME.eSCENENAME_INGAMESCENE)
        {
            // 이펙트 
            Dictionary<string, GameObject> effPrefab = new Dictionary<string, GameObject>();
            int indexCount = Shared.SharedTableManager.ResEffect.Dictionary.Count;
            for (int n = 1; n < indexCount + 1; n++)
            {
                string effectName = Shared.SharedTableManager.ResEffect.Get(n).ResName;
                string keyName = Shared.SharedTableManager.ResEffect.Get(n).TypeName;
                GameObject eff = Resources.Load("Effects/" + effectName) as GameObject;
                effPrefab.Add(keyName, eff);
            }
            PrefabPool.Add(eRESPREFABTYPE.eRESPREFABTYPE_EFFECT, effPrefab);

            
            // 케릭터
            Dictionary<string, GameObject> charPrefab = new Dictionary<string, GameObject>();
            indexCount = Shared.SharedTableManager.MonsterInfo.Dictionary.Count;
            bool isLoad = false;
            for (int n = 1; n < indexCount + 1; n++)
            {
                GameObject charac = null;
                if (!isLoad) // 플레이어
                {
                    charac = Resources.Load("Characters/PlayerObj") as GameObject;
                    charPrefab.Add("Player", charac);
                    isLoad = true;
                }
                string charName = Shared.SharedTableManager.MonsterInfo.Get(n).PrefabName; 
                charac = Resources.Load("Characters/" + charName) as GameObject;
                charPrefab.Add(charName, charac); // 테이블에 빈칸 하나 있어서 오류 잡는데 30분걸림 테이블 확인해야함
            }
            PrefabPool.Add(eRESPREFABTYPE.eRESPREFABTYPE_CHARACTER, charPrefab);

            // UI
            Dictionary<string, GameObject> uiPrefab = new Dictionary<string, GameObject>();
            indexCount = Shared.SharedTableManager.UIPrefab.Dictionary.Count;
            for (int n = 1; n < indexCount + 1; n++)
            {
                string uiName = Shared.SharedTableManager.UIPrefab.Get(n).PrefabName;
                GameObject ui = Resources.Load("UIs/" + uiName) as GameObject;
                uiPrefab.Add(uiName, ui);
            }
            PrefabPool.Add(eRESPREFABTYPE.eRESPREFABTYPE_UI, uiPrefab);

            // 아이템
            Dictionary<string, GameObject> WeaponPrefab = new Dictionary<string, GameObject>(); // 무기
            indexCount = Shared.SharedTableManager.WeaponItemInfo.Dictionary.Count;
            for (int n = 1; n < indexCount + 1; n++)
            {
                string uiName = Shared.SharedTableManager.WeaponItemInfo.Get(n).PrefabName;
                GameObject ui = Resources.Load("Items/WeaPons/" + uiName) as GameObject;
                WeaponPrefab.Add(uiName, ui);
            }
            PrefabPool.Add(eRESPREFABTYPE.eRESPREFABTYPE_WEAPON, WeaponPrefab);

            Dictionary<string, GameObject> ConsumptionPrefab = new Dictionary<string, GameObject>(); //소비
            indexCount = Shared.SharedTableManager.ConsumptionItemInfo.Dictionary.Count;
            for (int n = 1; n < indexCount + 1; n++)
            {
                string uiName = Shared.SharedTableManager.ConsumptionItemInfo.Get(n).ItemName;
                GameObject ui = Resources.Load("Items/Consumptions/" + uiName) as GameObject;
                ConsumptionPrefab.Add(uiName, ui);
            }
            PrefabPool.Add(eRESPREFABTYPE.eRESPREFABTYPE_CONSUMPTION, ConsumptionPrefab);

            Dictionary<string, GameObject> ETCItemPrefab = new Dictionary<string, GameObject>(); // 기타
            indexCount = Shared.SharedTableManager.ETCItemInfo.Dictionary.Count;
            for (int n = 1; n < indexCount + 1; n++)
            {
                string uiName = Shared.SharedTableManager.ETCItemInfo.Get(n).ItemName;
                GameObject ui = Resources.Load("Items/ETCs/" + uiName) as GameObject;
                ETCItemPrefab.Add(uiName, ui);
            }
            PrefabPool.Add(eRESPREFABTYPE.eRESPREFABTYPE_ETC, ETCItemPrefab);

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
        if (!PrefabPool.ContainsKey(eRESPREFABTYPE.eRESPREFABTYPE_EFFECT))
        {
            return null;
        }

        if (!PrefabPool[eRESPREFABTYPE.eRESPREFABTYPE_EFFECT].ContainsKey(_Key))
        {
            return null;
        }

        return PrefabPool[eRESPREFABTYPE.eRESPREFABTYPE_EFFECT][_Key];
    }
    
    public GameObject GetEffPrefab(eEFFECTTYPE _Type)
    {
        return GetEffPrefab(_Type.ToString());
    }

    public GameObject GetCharPrefab(string _Key)
    {
        if (!PrefabPool.ContainsKey(eRESPREFABTYPE.eRESPREFABTYPE_CHARACTER))
        {
            return null;
        }
        
        if (!PrefabPool[eRESPREFABTYPE.eRESPREFABTYPE_CHARACTER].ContainsKey(_Key))
        {
           
            return null;
        }

        return PrefabPool[eRESPREFABTYPE.eRESPREFABTYPE_CHARACTER][_Key];
    }

    public GameObject GetUIPreFab(string _Key)
    {
        if (!PrefabPool.ContainsKey(eRESPREFABTYPE.eRESPREFABTYPE_UI))
        {
            return null;
        }

        if (!PrefabPool[eRESPREFABTYPE.eRESPREFABTYPE_UI].ContainsKey(_Key))
        {

            return null;
        }

        return PrefabPool[eRESPREFABTYPE.eRESPREFABTYPE_UI][_Key];
    }

    public GameObject GetWeaponPreFab(string _Key)
    {
        if (!PrefabPool.ContainsKey(eRESPREFABTYPE.eRESPREFABTYPE_WEAPON))
        {
            return null;
        }

        if (!PrefabPool[eRESPREFABTYPE.eRESPREFABTYPE_WEAPON].ContainsKey(_Key))
        {

            return null;
        }

        return PrefabPool[eRESPREFABTYPE.eRESPREFABTYPE_WEAPON][_Key];
    }

    public GameObject GetConsumptionItemPreFab(string _Key)
    {
        if (!PrefabPool.ContainsKey(eRESPREFABTYPE.eRESPREFABTYPE_CONSUMPTION))
        {
            return null;
        }

        if (!PrefabPool[eRESPREFABTYPE.eRESPREFABTYPE_CONSUMPTION].ContainsKey(_Key))
        {

            return null;
        }

        return PrefabPool[eRESPREFABTYPE.eRESPREFABTYPE_CONSUMPTION][_Key];
    }

    public GameObject GetETCItemPreFab(string _Key)
    {
        if (!PrefabPool.ContainsKey(eRESPREFABTYPE.eRESPREFABTYPE_ETC))
        {
            return null;
        }

        if (!PrefabPool[eRESPREFABTYPE.eRESPREFABTYPE_ETC].ContainsKey(_Key))
        {

            return null;
        }

        return PrefabPool[eRESPREFABTYPE.eRESPREFABTYPE_ETC][_Key];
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
    void SettingTipMessages()
    {
        if (TipTextList.Count != 0)
        {
            TipTextList.Clear();
        }

        for (int i = 0; i < Shared.SharedTableManager.TIPMessageInfo.Dictionary.Count; i++)
        {
            TipTextList.Add(Shared.SharedTableManager.TIPMessageInfo.Get(i).Text);
        }
    }

    public string GetTipMessages(int n)
    {
        SettingTipMessages();

        return TipTextList[n];
    }

    public string GetRandomTipMessage()
    {
        int index = UnityEngine.Random.Range(0, TipTextList.Count - 1);
        return "팁"/*TipTextList[index]*/; 
    }
}
