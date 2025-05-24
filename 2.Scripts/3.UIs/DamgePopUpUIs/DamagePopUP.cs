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
		for (int i = 0; i < DigitImages.Length; i++)
        {
            DigitImages[i].gameObject.SetActive(false);
        }
        AnimatorObj = this.gameObject.GetComponent<Animator>();
        ParentCanvas = GetComponentInParent<Canvas>();
    }

	public void Setup(int _DamageAmount)
	{
		this.gameObject.SetActive(true); // 먼저 활성화

		if (AnimatorObj == null)
			AnimatorObj = GetComponent<Animator>();

		Transform current = transform;
		current = this.transform.parent;

		while (current != null)
		{
			if (!current.gameObject.activeSelf)
			{
				current.gameObject.SetActive(true);
			}
			current = current.parent;
		}

		_DamageAmount = Mathf.Clamp(_DamageAmount, 0, 999);
		Debug.Log(_DamageAmount);

		string hundreds = ((_DamageAmount / 100) % 10).ToString();
		string tens = ((_DamageAmount / 10) % 10).ToString();
		string ones = (_DamageAmount % 10).ToString();

		if (_DamageAmount >= 100)
		{
			DigitImages[0].gameObject.SetActive(true);
			DigitImages[0].sprite = Shared.SharedSceneManager.GetSpriteAtlas("NumberAtlas", hundreds);
			DigitImages[1].gameObject.SetActive(true);
			DigitImages[1].sprite = Shared.SharedSceneManager.GetSpriteAtlas("NumberAtlas", tens);
			DigitImages[2].gameObject.SetActive(true);
			DigitImages[2].sprite = Shared.SharedSceneManager.GetSpriteAtlas("NumberAtlas", ones);
		}
		else if (_DamageAmount >= 10)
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

		if (this.gameObject.activeInHierarchy)
			Shared.SharedUIManager.StartCoroutine(ShowDamage());
		else
			Debug.LogError("GameObject still inactive!");
	}

    public IEnumerator ShowDamage()
    {
		yield return null;
        float scale = ParentCanvas.transform.localScale.x;


        AnimatorObj.Rebind();
        AnimatorObj.Update(0f);
        if (scale > 0.1f)
            this.AnimatorObj.SetBool("UPForPlayer", true);
        else
            this.AnimatorObj.SetBool("UP", true);

        float second = 0;
        while (second <= 0.5f)
        {
            second += Time.deltaTime;
            yield return null;
        }
        if (scale > 0.1f)
            this.AnimatorObj.SetBool("UPForPlayer", false);
        else
            this.AnimatorObj.SetBool("UP", false);
        this.gameObject.SetActive(false);
	}

}
