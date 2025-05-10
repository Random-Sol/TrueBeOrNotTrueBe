using System.Collections;
using System.Collections.Generic;
using DefineEnums;
using UnityEngine;
using UnityEngine.UI;

public class MinimapCamera : MonoBehaviour
{
    [SerializeField] RectTransform MinimapRect;
    private Image PlayerPosition;
    private Vector2 MinLimit = new Vector2(40f, 40f);  // x, z 최소값
    private Vector2 MaxLimit = new Vector2(160f, 160f); // x, z 최대값
    private Coroutine TrackingCoroutine;
    private float FixedHeight = 100f; // y축 고정 높이
    private Camera MinimapCam;

    private void Awake()
    {
        if (Shared.MinimapCamera == null)
            Shared.MinimapCamera = this;
        MinimapCam = GetComponent<Camera>();
    }
    private void Start()
    {
        
    }

    public void StartTracking()
    {
        if (MinimapRect == null)
        {
            UIMiniMapWnd wnd = Shared.SharedUIManager.Get<UIMiniMapWnd>(eINGAMEUINAME.eINGAMEUINAME_MINIMAPWINDOW);
            MinimapRect = wnd.GetMapBGRectTransform();
            PlayerPosition = wnd.GetPlayerPositionDot();
        }
        if (TrackingCoroutine != null)
            StopCoroutine(TrackingCoroutine);
        TrackingCoroutine = StartCoroutine(MinimapTracking());
        PlayerPosition.gameObject.SetActive(true);
    }

    public void StopTracking()
    {
        if (TrackingCoroutine != null)
        {
            StopCoroutine(TrackingCoroutine);
            TrackingCoroutine = null;
            PlayerPosition.gameObject.SetActive(false);
        }
    }

    public IEnumerator MinimapTracking()
    {
        while (true)
        {
            if (Shared.SharedIngameManager.PlayerObj != null)
            {
                Vector3 newPosition = Shared.SharedIngameManager.PlayerObj.transform.position;
                newPosition.x = Mathf.Clamp(newPosition.x, MinLimit.x, MaxLimit.x);
                newPosition.z = Mathf.Clamp(newPosition.z, MinLimit.y, MaxLimit.y);
                newPosition.y = FixedHeight;
                transform.position = newPosition;
                Debug.Log(MinimapCam);
                // 플레이어 UI 마커 위치 업데이트
                Vector3 screenPos = MinimapCam.WorldToViewportPoint(Shared.SharedIngameManager.PlayerObj.transform.position);
                
                PlayerPosition.rectTransform.anchoredPosition = new Vector2(
                    (screenPos.x - 0.5f) * MinimapRect.sizeDelta.x,
                    (screenPos.y - 0.5f) * MinimapRect.sizeDelta.y
                );
            }
            yield return null;
        }
    }
}


