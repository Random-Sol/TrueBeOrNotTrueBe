using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DefineEnums;

public class UILoaddingWindow : MonoBehaviour
{
    const string LoaddingDialog = "Loadding";
    const float DotWaitTime = 0.4f;
    const int MaxDotCount = 7;

    [SerializeField] Text TextLoadding;     // ......의 개수가 계속 변함
    [SerializeField] Text TextTip;          // 중간중간 팁이 나옴.
    [SerializeField] Slider BarLoaading;   // 10초동안 바가 차오르고,
    [SerializeField] Animator DoorAniCtrl; // 10초 후 문이 열림.
    [SerializeField] Text ProgressText;

    private float PassTime;
    private int NowDotCount;

    //임시 -> 애니메이션 확인용
    float _barCheckTime;

    void Awake()
    {
        DoorAniFunction scr = GetComponentInChildren<DoorAniFunction>();
        scr.InitData(this);
    }

    void Start()
    {
        Open();
    }

    void Update()
    {
        if (TextLoadding.gameObject.activeSelf)
        {
            PassTime += Time.deltaTime;
            if (PassTime >= DotWaitTime)
            {
                PassTime -= DotWaitTime;
                NowDotCount++;
                if (NowDotCount >= MaxDotCount)
                    NowDotCount = 0;
                TextLoadding.text = LoaddingDialog;
                for (int n = 0; n < NowDotCount; n++)
                    TextLoadding.text += ".";
            }
        }
    }

    public void Close()
    {
        TextLoadding.gameObject.SetActive(false);
        TextTip.transform.parent.gameObject.SetActive(false);
        BarLoaading.gameObject.SetActive(false);

        DoorAniCtrl.SetBool("IsOpen", true);
    }
    public void Open()
    {
        gameObject.SetActive(true);     //인게임매니저로딩

        TextLoadding.gameObject.SetActive(false);
        TextTip.transform.parent.gameObject.SetActive(false);
        BarLoaading.gameObject.SetActive(false);

        DoorAniCtrl.SetBool("IsOpen", false);
        //TextTip.text = Shared.SharedResPoolManager.GetRandomTipMessage();
        BarLoaading.value = 0;
        TextLoadding.text = LoaddingDialog;


        PassTime = 0;
        NowDotCount = 0;
    }

    public void OpenedDoor()
    {
        gameObject.SetActive(false);
    }
    public void ClosedDoor()
    {
        TextLoadding.gameObject.SetActive(true);
        TextTip.transform.parent.gameObject.SetActive(true);
        BarLoaading.gameObject.SetActive(true);
    }

    public void SetBarRate(float rate)
    {
        BarLoaading.value = rate;
		ProgressText.text = string.Format(rate + "%" );
    }


}
