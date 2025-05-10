using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TargetPoint : MonoBehaviour
{
    public int QuestId; // 연관된 퀘스트 ID

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log(other);
        if (other.CompareTag("Player"))
        {
            
            Shared.SharedIngameManager.QuestManagerObj.UpdateQuestProgress( (int)eQUESTTYPE.eQUESTTYPE_REACH_LOCATION, 1 );
        }
    }
}
