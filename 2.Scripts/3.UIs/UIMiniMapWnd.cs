using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIMiniMapWnd : MonoBehaviour
{
    [SerializeField] Text MapName;

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void Open(string _MapName)
    {
        gameObject.SetActive(true);

        Canvas canvas = GetComponent<Canvas>();
        canvas.worldCamera = Shared.UIManager.UiCam;
        MapName.text = _MapName;
    }


}
