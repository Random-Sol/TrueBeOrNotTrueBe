using System.Collections;
using System.Collections.Generic;
using DefineEnums;
using UnityEngine;
using UnityEngine.UI;

public class UIScoreBox : MonoBehaviour
{
    [SerializeField] Image MonsterImage;
    [SerializeField] Text MonsterCount;
    [SerializeField] Text Score;

    public void Open(int _MonsterIdx)
    {
        gameObject.SetActive(true);

        TableMonsterInfo.Info monsterInfo = Shared.SharedTableManager.MonsterInfo.Get(_MonsterIdx);

        MonsterImage.sprite = Shared.SharedSceneManager.GetSpriteAtlas("MosterIConAtlas", monsterInfo.PrefabName);

        int monsterCount = Shared.SharedIngameManager.KilCountByMonster[(eMONSTERTYPE)_MonsterIdx];
		MonsterCount.text = monsterCount.ToString();
        int monsterScore = 0;
        switch((eMONSTERTYPE)_MonsterIdx)
        {
			case eMONSTERTYPE.eMONSTERTYPE_ZOMBIE1:
				monsterScore = 3;
				break;
			case eMONSTERTYPE.eMONSTERTYPE_MUTANT:
				monsterScore = 15;
				break;
		}
        Score.text = (monsterCount * monsterScore).ToString();
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

}
