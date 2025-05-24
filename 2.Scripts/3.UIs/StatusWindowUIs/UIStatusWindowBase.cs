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
        if (Shared.SharedIngameManager.AIPlayerObj == null) 
            return;
        if (gameObject.activeSelf)         // 비활성화 타이머
        {
            PassTime += Time.deltaTime;
            HpBar.transform.rotation = Shared.IngameManager.PlayerObj.ActionCamaraObject.transform.rotation;
            if (PassTime >= DefineUtility._visibleTime)
                this.gameObject.SetActive(false);
        }
    }

    protected virtual void LateUpdate()
    {
        if (gameObject.activeInHierarchy && tag != "Player")
        {
            transform.LookAt(MyCanvas.worldCamera.transform);
        }
    }

    public virtual void InitData(string Name, float Rate = 1)
    {
        MyCanvas = GetComponent<Canvas>();
        if(TextName != null)
			TextName.text = Name;
		HpBar.value = Rate;
        MyCanvas.worldCamera = Camera.main;
		PassTime = 0;
	}

    public virtual void WindowVisible(bool IsOn)
    {
        if (IsOn && !gameObject.activeInHierarchy)
        {
            gameObject.SetActive(true);
        }
        else if (!IsOn && gameObject.activeInHierarchy)
        {
            gameObject.SetActive(false);
        }
        PassTime = 0;
	}

    public virtual void SetRate(float rate)
    {
        if (Mathf.Abs(HpBar.value - rate) > 0.001f) // 플레이어 공격할때 자꾸 깜빡여서 넣음
        {
            HpBar.value = rate;
            PassTime = 0;
            WindowVisible(true);
        }
        else
        {
            HpBar.value = rate;
        }
    }
}
// 카메라는 뷰포트위치에 그린다. (백버퍼)백버퍼도 텍스쳐이다. 
// 텍스쳐를 쓰는건 Raw이미지 밖에 없다. SNS랑 연동되는게임같은거에도 사용된다. 이미지를 연동해서 다운받는경우 RAW이미지를 텍스쳐로 다운받아 사용하기도한다. 
// 아틀라스만들때 패킹에 에로우 로테이션이랑 타이트패킹 해제해야한다.