using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIInGameMain : MonoBehaviour
{
    public void OnClickPaused()
    {
        Time.timeScale = 0f;
        Shared.SharedUIManager.Get<UIPaused>(eINGAMEUINAME.eINGAMEUINAME_UIPAUSED).Open();
    }

    
}
