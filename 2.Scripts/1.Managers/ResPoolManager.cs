using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DefineEnums;
using System;

public class ResPoolManager : MonoBehaviour
{
    Dictionary<eRECPREFABTYPE, Dictionary<string, GameObject>> PrefabPool;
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
        PrefabPool = new Dictionary<eRECPREFABTYPE, Dictionary<string, GameObject>>();
        Shared.SharedTableManager.Init();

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
            PrefabPool.Add(eRECPREFABTYPE.eRECPREFABTYPE_EFFECT, effPrefab);

            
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
            PrefabPool.Add(eRECPREFABTYPE.eRECPREFABTYPE_CHARACTER, charPrefab);

            // UI
            Dictionary<string, GameObject> uiPrefab = new Dictionary<string, GameObject>();
            indexCount = Shared.SharedTableManager.UIPrefab.Dictionary.Count;
            for (int n = 1; n < indexCount + 1; n++)
            {
                string uiName = Shared.SharedTableManager.UIPrefab.Get(n).PrefabName;
                GameObject ui = Resources.Load("UIs/" + uiName) as GameObject;
                uiPrefab.Add(uiName, ui);
                Debug.Log(ui);
            }
            PrefabPool.Add(eRECPREFABTYPE.eRECPREFABTYPE_UI, uiPrefab);

            Dictionary<string, GameObject> WeaponPrefab = new Dictionary<string, GameObject>();
            indexCount = Shared.SharedTableManager.WeaponPrefab.Dictionary.Count;
            for (int n = 1; n < indexCount + 1; n++)
            {
                string uiName = Shared.SharedTableManager.WeaponPrefab.Get(n).PrefabName;
                GameObject ui = Resources.Load("WeaPons/" + uiName) as GameObject;
                WeaponPrefab.Add(uiName, ui);
            }
            PrefabPool.Add(eRECPREFABTYPE.eRECPREFABTYPE_WEAPON, WeaponPrefab);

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
        if (!PrefabPool.ContainsKey(eRECPREFABTYPE.eRECPREFABTYPE_EFFECT))
        {
            return null;
        }

        if (!PrefabPool[eRECPREFABTYPE.eRECPREFABTYPE_EFFECT].ContainsKey(_Key))
        {
            return null;
        }

        return PrefabPool[eRECPREFABTYPE.eRECPREFABTYPE_EFFECT][_Key];
    }
    
    public GameObject GetEffPrefab(EffectType _Type)
    {
        return GetEffPrefab(_Type.ToString());
    }

    public GameObject GetCharPrefab(string _Key)
    {
        if (!PrefabPool.ContainsKey(eRECPREFABTYPE.eRECPREFABTYPE_CHARACTER))
        {
            return null;
        }
        
        if (!PrefabPool[eRECPREFABTYPE.eRECPREFABTYPE_CHARACTER].ContainsKey(_Key))
        {
           
            return null;
        }

        return PrefabPool[eRECPREFABTYPE.eRECPREFABTYPE_CHARACTER][_Key];
    }

    public GameObject GetUIPreFab(string _Key)
    {
        if (!PrefabPool.ContainsKey(eRECPREFABTYPE.eRECPREFABTYPE_UI))
        {
            return null;
        }

        if (!PrefabPool[eRECPREFABTYPE.eRECPREFABTYPE_UI].ContainsKey(_Key))
        {

            return null;
        }

        return PrefabPool[eRECPREFABTYPE.eRECPREFABTYPE_UI][_Key];
    }

    public GameObject GetWeaponPreFab(string _Key)
    {
        if (!PrefabPool.ContainsKey(eRECPREFABTYPE.eRECPREFABTYPE_WEAPON))
        {
            return null;
        }

        if (!PrefabPool[eRECPREFABTYPE.eRECPREFABTYPE_WEAPON].ContainsKey(_Key))
        {

            return null;
        }

        return PrefabPool[eRECPREFABTYPE.eRECPREFABTYPE_WEAPON][_Key];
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
