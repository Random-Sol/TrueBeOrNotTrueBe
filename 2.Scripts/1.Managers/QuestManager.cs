using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum eQUESTTYPE
{
    eQUESTTYPE_KILL_MONSTER,
    eQUESTTYPE_COLLECT_ITEM,
    eQUESTTYPE_REACH_LOCATION
}

public class QuestManager 
{
    public List<TableQuestInfo.Info> ActiveQuests = new List<TableQuestInfo.Info>();
    private Dictionary<int, int> QuestProgress = new Dictionary<int, int>(); // QuestId, CurrentAmount
    private UIQuestWindow UIQuestWindowObj;

    public void InitializeStageQuests(int _StageNum)
    {
        ActiveQuests = Shared.SharedTableManager.QuestInfo.GetQuestsFromStage(_StageNum); // 스테이지의 퀘스트 초기화
        UIQuestWindowObj = Shared.SharedUIManager.Get<UIQuestWindow>(DefineEnums.eINGAMEUINAME.eINGAMEUINAME_QUESTWINDOW);
        UIQuestWindowObj.InitializeQuestBoxes(ActiveQuests);

        QuestProgress.Clear(); // 진행도 초기화
        foreach (TableQuestInfo.Info quest in ActiveQuests)
        {
            //QuestProgress.Add(quest.Index, 0);
            QuestProgress[quest.Index] = 0;
        }
    }
    public void UpdateQuestProgress(int _QuestId, int _Amount)
    {
        TableQuestInfo.Info targetQuest = null;
        
        foreach (TableQuestInfo.Info quest in ActiveQuests) // ActiveQuests 리스트에서 해당 QuestId를 가진 퀘스트 찾기
        {
            if (quest.QusetType == _QuestId)
            {
                targetQuest = quest;
                break; // 찾았으면 더 이상 순회하지 않음
            }
        }
        if (targetQuest != null) // 해당 퀘스트가 존재하면 진행도 업데이트
        {
            int currentAmount = QuestProgress[targetQuest.Index];
            Debug.Log(currentAmount);
            QuestProgress[targetQuest.Index] = Mathf.Min(currentAmount + _Amount, targetQuest.QuestObjectives);

            Shared.SharedUIManager.Get<UIQuestWindow>(DefineEnums.eINGAMEUINAME.eINGAMEUINAME_QUESTWINDOW).UpdateQuestList(targetQuest.Index, QuestProgress[targetQuest.Index]);
        }

        // 모든 퀘스트 완료 여부 확인
        if (AllQuestsCompleted())
        {
            Shared.SharedIngameManager.EndGmae(); // 스테이지 클리어 처리
        }


    }

    public bool AllQuestsCompleted()
    {
        foreach (TableQuestInfo.Info quest in ActiveQuests)
        {
            if (QuestProgress[quest.Index] < quest.QuestObjectives)
            {
                return false;
            }
        }
        return true;
    }

    public int GetCurrentProgress(int _QuestId)
    {
        return QuestProgress.ContainsKey(_QuestId) ? QuestProgress[_QuestId] : 0;
    }
}
