using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DefineEnums;

public abstract class UIStatusWindowBase : MonoBehaviour
{
    [SerializeField] protected TextMeshProUGUI TextName;
    [SerializeField] protected Slider HpBar;
    [SerializeField] protected Text HPText;

    protected Canvas MyCanvas;
    protected float PassTime;

    protected virtual void Update()
    {
        if (Shared.SharedIngameManager.AIPlayerObj == null) return;

        if (this.gameObject.tag != "Player")        // 카메라 방향 설정
            transform.LookAt(MyCanvas.worldCamera.transform);

        if (gameObject.activeSelf)         // 비활성화 타이머
        {
            PassTime += Time.deltaTime;
            HpBar.transform.rotation = Shared.IngameManager.PlayerObj.ActionCamaraObject.transform.rotation;

            if (PassTime >= DefineUtility._visibleTime)
                gameObject.SetActive(false);
        }
    }

    public virtual void InitData(string name, float rate = 1)
    {
        MyCanvas = GetComponent<Canvas>();
        if (this.gameObject != Shared.SharedIngameManager.PlayerObj) 
            TextName.text = name;
        HpBar.value = rate;
        MyCanvas.worldCamera = Camera.main;
    }

    public virtual void WindowVisible(bool _IsOn)
    {
        gameObject.SetActive(_IsOn);
    }

    public virtual void SetRate(float rate)
    {
        HpBar.value = rate;

        PassTime = 0;
        WindowVisible(true);
    }
}
// 카메라는 뷰포트위치에 그린다. (백버퍼)백버퍼도 텍스쳐이다. 
// 텍스쳐를 쓰는건 Raw이미지 밖에 없다. SNS랑 연동되는게임같은거에도 사용된다. 이미지를 연동해서 다운받는경우 RAW이미지를 텍스쳐로 다운받아 사용하기도한다. 
// 아틀라스만들때 패킹에 에로우 로테이션이랑 타이트패킹 해제해야한다.