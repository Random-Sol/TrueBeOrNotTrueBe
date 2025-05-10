using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireCtrl : MonoBehaviour
{
	[SerializeField] MeshRenderer MuzzleFlash;  //머즐이펙트 참조
	[SerializeField] GameObject EffectObject;
	private void Start()
	{
		EffectObject.SetActive(false);	
		MuzzleFlash.enabled = false;
	}

	public void Fire()
	{
		//Debug.Log(MuzzleFlash.gameObject);
		//MuzzleFlash.gameObject.SetActive(true); 
		//StartCoroutine(ShowMuzzleFlash()); //총구화염효과 코루틴함수 호출
		MuzzleFlash.gameObject.SetActive(true);
		MuzzleFlash.enabled = true; // MeshRenderer 활성화
		Shared.SharedIngameManager.StartCoroutine(ShowMuzzleFlash());
	}
	IEnumerator ShowMuzzleFlash()
	{
		//float angle = Random.Range(0, 360);
		//MuzzleFlash.transform.localRotation = Quaternion.Euler(0, 0, angle); 
		//float scale = Random.Range(0.5f, 1.0f);
		//MuzzleFlash.transform.localScale = Vector3.one * scale; 
		MuzzleFlash.enabled = true; 
		yield return new WaitForSeconds(0.2f); 
		MuzzleFlash.enabled = false;  
		MuzzleFlash.gameObject.SetActive(false); 
	}
}
