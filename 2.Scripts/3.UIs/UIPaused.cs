using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class UIPaused : MonoBehaviour
{
    [SerializeField] Text TotalKillCount;
    [SerializeField] Slider BGMVolume;
    [SerializeField] Slider SFXVolume;



    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void Open()
    {
        Shared.SharedUIManager.IsPaused = false;
        gameObject.SetActive(true);
        SetTotalkillCount();
    }

    public void SetTotalkillCount()
    {
        TotalKillCount.text = Shared.SharedIngameManager.NowParameter.ToString();
    }

    public void OnClickResume()
    {
        Shared.SharedUIManager.IsPaused = true;
        Time.timeScale = 1f;
        Close();
    }
}
