using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class UIInGameMain : MonoBehaviour
{
    AIPlayer AIPlayerObj;
    Image RunImage;
    Color RunImageBaseColor;

    void Start()
    {
        AIPlayerObj = Shared.SharedIngameManager.AIPlayerObj;
        RunImage = GameObject.Find("RunImage").GetComponent<Image>();
        RunImageBaseColor = RunImage.color;
    }

    public void OnClickPaused()
    {
        Time.timeScale = 0f;
        Shared.SharedUIManager.Get<UIPaused>(eINGAMEUINAME.eINGAMEUINAME_UIPAUSED).Open();
    }

    public void OnClickAttack()
    {
        AIPlayerObj.IsAttack = true;
    }

    public void OnClickSkill1()
    {

    }

    public void OnClickPotion()
    {

    }

    public void OnClickRun()
    {
        if (AIPlayerObj.IsRun == true)
        {
            AIPlayerObj.IsRun = false;
        }
        else
        {
            AIPlayerObj.IsRun = true;
        }

        if (AIPlayerObj.IsRun)
        {
            RunImage.color = Color.black;
        }
        else
        {
            RunImage.color = RunImageBaseColor;
        }
    }

    public void OnClickJump()
    {
        AIPlayerObj.IsJump = true;
    }
}
