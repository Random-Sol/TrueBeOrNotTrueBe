using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIFadeInOut : MonoBehaviour
{
    [SerializeField] Text TargetText; // Text 또는 Image 등 Graphic 컴포넌트
    [SerializeField] GameObject IntroPanel;
    [SerializeField] GameObject LoginPanel;  
    public bool IsFadeIn = true;
    public float FadedTime = 2f;

    private Coroutine fadeCoroutine;

    void Start()
    {
        fadeCoroutine = StartCoroutine(FadeLoop());
    }

    public void OnIntroPanelClicked()
    {
        CanvasGroup cg = IntroPanel.GetComponent<CanvasGroup>();
        if (cg != null)
        {
            cg.alpha = 0.3f; // 0에 가까울수록 더 투명 (0=완전투명, 1=불투명)
            cg.interactable = false; // 클릭 등 UI 상호작용 막기
            cg.blocksRaycasts = false; // 클릭이 뒤로 통과되게
        }
        LoginPanel.SetActive(true);
    }
    

    IEnumerator FadeLoop()
    {
        while (true)
        {
            if (IsFadeIn)
            {
                yield return StartCoroutine(CoFade(1f, 0f)); // FadeIn: 보였다가 사라짐
                IsFadeIn = false;
            }
            else
            {
                yield return StartCoroutine(CoFade(0f, 1f)); // FadeOut: 사라졌다가 보임
                IsFadeIn = true;
            }
        }
    }

    IEnumerator CoFade(float from, float to)
    {
        float elapsed = 0f;
        Color color = TargetText.color;

        while (elapsed < FadedTime)
        {
            float alpha = Mathf.Lerp(from, to, elapsed / FadedTime);
            TargetText.color = new Color(color.r, color.g, color.b, alpha);
            elapsed += Time.deltaTime;
            yield return null;
        }
        TargetText.color = new Color(color.r, color.g, color.b, to);
    }

}
