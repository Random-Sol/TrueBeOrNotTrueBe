using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIMiniMapWnd : MonoBehaviour
{
    [SerializeField] Text MapName;
    [SerializeField] RectTransform MapBGRectTransform;
    [SerializeField] Image PlayerPositionDot;
    MinimapCamera MinimapCameraObj;

    private void Start()
    {
        MinimapCameraObj = Shared.SharedMinimapCamera;
    }

    public void Close()
    {
        gameObject.SetActive(false);
        MinimapCameraObj.StopTracking();
    }

    public void Open(string _MapName)
    {
        gameObject.SetActive(true);

        Canvas canvas = GetComponent<Canvas>();
        canvas.worldCamera = Shared.UIManager.UiCam;
        MapName.text = _MapName;
        if (MinimapCameraObj == null)
        { MinimapCameraObj = Shared.SharedMinimapCamera; }
        MinimapCameraObj.StartTracking();
    }

    public RectTransform GetMapBGRectTransform()
    {
        return MapBGRectTransform;
    }

    public Image GetPlayerPositionDot()
    {
        return PlayerPositionDot;
    }
}
