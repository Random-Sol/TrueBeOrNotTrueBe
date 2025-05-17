using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIQuestBox : MonoBehaviour
{
    [SerializeField] Text QuestNameText;
    [SerializeField] Text QuestProgressText;

    public int QuestId { get; private set; } // 연결된 퀘스트 ID

    public void Open()
    {
        gameObject.SetActive(true);

    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void Initialize(TableQuestInfo.Info questInfo, int currentProgress)
    {
        QuestId = questInfo.Index;
        QuestNameText.text = questInfo.QuestName;
        eQUESTTYPE type = (eQUESTTYPE)questInfo.QusetType;
        switch (type)
        {
            case eQUESTTYPE.eQUESTTYPE_KILL_MONSTER:
                QuestProgressText.text = string.Format("{0} / {1}", currentProgress, questInfo.QuestObjectives);
                break;
            case eQUESTTYPE.eQUESTTYPE_COLLECT_ITEM:

                break;
            case eQUESTTYPE.eQUESTTYPE_REACH_LOCATION:
                string clear = (currentProgress == questInfo.QuestObjectives) ? "미션 성공" : "미션 진행 중";
                QuestProgressText.text = string.Format(clear);
                break;

        }

        
    }

}
