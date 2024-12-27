using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIFadeInOut : MonoBehaviour
{
    public bool IsFadeIn; // true=FadeIn, false=FadeOut
    public GameObject panel; // 불투명도를 조절할 Panel 오브젝트
    float FadedTime = 2f; // 총 소요 시간
    float DetaTime;

    void Start()
    {
        if (!panel)
        {
            Debug.LogError("Panel 오브젝트를 찾을 수 없습니다.");
            return;
        }

    IsFadeIn = true;
        
    }

    private void Update()
    {
        DetaTime += Time.deltaTime;
        if (DetaTime > FadedTime)
        {
            if (IsFadeIn)
            {
                StopCoroutine(CoFadeOut());
                StartCoroutine(CoFadeIn());
                
                DetaTime = 0;
            }
            else
            {
                StopCoroutine(CoFadeIn());
                StartCoroutine(CoFadeOut());
                
                DetaTime = 0;
            }
        }
    }


    IEnumerator CoFadeIn()
    {
        float elapsedTime = 0f; // 누적 경과 시간

        while (elapsedTime <= FadedTime)
        {
            panel.GetComponent<CanvasRenderer>().SetAlpha(Mathf.Lerp(1f, 0f, elapsedTime / FadedTime));

            elapsedTime += Time.deltaTime;
            Debug.Log("Fade In 중...");
            yield return null;
        }
        Debug.Log("Fade In 끝");
        IsFadeIn = false;
        yield break;
    }

    IEnumerator CoFadeOut()
    {
        float elapsedTime = 0f; // 누적 경과 시간


        while (elapsedTime <= FadedTime)
        {
            panel.GetComponent<CanvasRenderer>().SetAlpha(Mathf.Lerp(0f, 1f, elapsedTime / FadedTime));

            elapsedTime += Time.deltaTime;
            Debug.Log("Fade Out 중...");
            yield return null;
        }

        Debug.Log("Fade Out 끝");
        IsFadeIn = true;
        yield break;
    }


}
