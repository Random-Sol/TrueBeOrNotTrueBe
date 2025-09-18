using System.Collections;
using System.Collections.Generic;
using ExitGames.Client.Photon.StructWrapping;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class DamagePopUP : MonoBehaviour // 고 렉트트렌스폼으로 시리얼라이즈로 추가해서 넣은다음 다시 구조해야함 그리고 ui팩토리new로받고 거기서 set으로 위치 지정해줘야함
{
    [SerializeField] private Image[] DigitImages;
    [SerializeField] private Animator AnimatorObj;
    [SerializeField] public RectTransform ContentTransform { get; private set; }

	private UIFactory UIFactoryObj;
	private Canvas ParentCanvas;

    private void Start()
    {
		UIFactoryObj = Shared.SharedUIManager.UIFactoryObj;
        AnimatorObj = this.gameObject.GetComponent<Animator>();
        ParentCanvas = this.gameObject.GetComponentInParent<Canvas>();
    }

	public void Setup(int _DamageAmount)
	{
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        if (AnimatorObj == null)
			AnimatorObj = GetComponent<Animator>();

        CalculateDamage(_DamageAmount);

        Shared.SharedUIManager.StartCoroutine(ShowDamage());
        
	}

    public IEnumerator ShowDamage()
    {
        if(ParentCanvas == null)
        {
            ParentCanvas = this.gameObject.GetComponentInParent<Canvas>();
        }

        float scale = ParentCanvas.transform.localScale.x;
        Debug.Log(scale);

        AnimatorObj.Rebind();
        AnimatorObj.Update(0f);

        if (scale > 0.1f)
        {
            this.AnimatorObj.SetBool("UPForPlayer", true);
        }
        else
        {
            this.AnimatorObj.SetBool("UP", true);
        }

        yield return new WaitForSeconds(1.8f);

        if (scale > 0.1f)
        {
            this.AnimatorObj.SetBool("UPForPlayer", false);
        }
        else
        {
            this.AnimatorObj.SetBool("UP", false);
        }

        foreach (Image img in DigitImages)
        {
            Debug.Log(img);
            img.gameObject.SetActive(false);
        }
        this.gameObject.SetActive(false);
	}


	private void CalculateDamage(int _Damage)
	{
        _Damage = Mathf.Clamp(_Damage, 0, 999);
        Debug.Log(_Damage);

        string hundreds = ((_Damage / 100) % 10).ToString();
        string tens = ((_Damage / 10) % 10).ToString();
        string ones = (_Damage % 10).ToString();

        foreach (Image img in DigitImages)
        {
            img.gameObject.SetActive(false);
            Debug.Log(img);
        }

        if (_Damage >= 100)
        {
            DigitImages[0].gameObject.SetActive(true);
            DigitImages[0].sprite = Shared.SharedSceneManager.GetSpriteAtlas("NumberAtlas", hundreds);
            DigitImages[1].gameObject.SetActive(true);
            DigitImages[1].sprite = Shared.SharedSceneManager.GetSpriteAtlas("NumberAtlas", tens);
            DigitImages[2].gameObject.SetActive(true);
            DigitImages[2].sprite = Shared.SharedSceneManager.GetSpriteAtlas("NumberAtlas", ones);
        }
        else if (_Damage >= 10)
        {
            DigitImages[0].gameObject.SetActive(false);
            DigitImages[1].gameObject.SetActive(true);
            DigitImages[1].sprite = Shared.SharedSceneManager.GetSpriteAtlas("NumberAtlas", tens);
            DigitImages[2].gameObject.SetActive(true);
            DigitImages[2].sprite = Shared.SharedSceneManager.GetSpriteAtlas("NumberAtlas", ones);
        }
        else
        {
            DigitImages[0].gameObject.SetActive(false);
            DigitImages[1].gameObject.SetActive(false);
            DigitImages[2].gameObject.SetActive(true);
            DigitImages[2].sprite = Shared.SharedSceneManager.GetSpriteAtlas("NumberAtlas", ones);
        }

        foreach (Image img in DigitImages)
        {
            Debug.Log(img.gameObject.activeSelf);
            
        }
    }
}
