using ExitGames.Client.Photon.StructWrapping;
using Photon.Pun.UtilityScripts;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIQuestWindow : MonoBehaviour
{
    [SerializeField] public Transform QuestContentTransform;
    [SerializeField] GameObject QuestWindow;
    public List<UIQuestBox> QuestBoxList = new List<UIQuestBox>();
    UIQuestBox QuestBox;



    public void OpenAndClose()
    {
        //QuestBox = Shared.SharedUIManager.Get<UIQuestBox>(DefineEnums.eINGAMEUINAME.eINGAMEUINAME_QUESTBOX);
        //QuestBox.transform.parent = QuestContentTransform.transform;
        //QuestWindow.SetActive(!QuestWindow.activeSelf);
        //if (QuestWindow.activeSelf == true)
        //{
        //    QuestButton.image.sprite = Shared.SharedSceneManager.GetSpriteAtlas("IconAtlas", "Crosshair_27");
        //    QuestBox.Open();
        //}
        //else
        //{
        //    QuestButton.image.sprite = Shared.SharedSceneManager.GetSpriteAtlas("IconAtlas", "White Book 2");
        //    QuestBox.Close();
        //}
    }

    public void InitializeQuestBoxes(List<TableQuestInfo.Info> _StageQuests)
    {

        foreach (TableQuestInfo.Info questInfo in _StageQuests) // 스테이지의 퀘스트 수만큼 QuestBox 생성
        {
            // 프리팹으로부터 새로운 QuestBox 인스턴스 생성
            GameObject box = Shared.UIManager.Get<UIQuestBox>(DefineEnums.eINGAMEUINAME.eINGAMEUINAME_QUESTBOX).gameObject;
            GameObject questBoxObj = Instantiate(box, QuestContentTransform);
            UIQuestBox newQuestBox = questBoxObj.GetComponent<UIQuestBox>();
            newQuestBox.Initialize(questInfo, Shared.SharedIngameManager.QuestManagerObj.GetCurrentProgress(questInfo.Index));
            QuestBoxList.Add(newQuestBox);
        }
    }

    public void ClearQuestBoxes()
    {
        foreach (UIQuestBox questBox in QuestBoxList)
        {
            if (questBox != null)
                Destroy(questBox.gameObject);
        }
        QuestBoxList.Clear();
    }

    public void UpdateQuestList(int _QuestId, int _CurrentProgress)
    {
        TableQuestInfo.Info questInfo = Shared.SharedTableManager.QuestInfo.Get(_QuestId);
        if (questInfo != null)
        {
            // questBoxList에서 해당 퀘스트 ID를 가진 QuestBox 찾기
            UIQuestBox targetQuestBox = null;

            for (int i = 0; i < QuestBoxList.Count; i++)
            {
                if (QuestBoxList[i].QuestId == _QuestId) // QuestBox에 QuestId가 설정되어 있어야 함
                {
                    targetQuestBox = QuestBoxList[i];
                    break;
                }
            }

            // 찾은 QuestBox 업데이트
            if (targetQuestBox != null)
            {
                targetQuestBox.Initialize(questInfo, _CurrentProgress);
            }
        }
    }
}
