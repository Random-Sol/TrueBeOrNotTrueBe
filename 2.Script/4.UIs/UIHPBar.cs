using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class UIHPBar : MonoBehaviour
{
    [SerializeField] GameObject PrefHPBar;
    [SerializeField] Canvas HPCanvas;

    RectTransform HPBar;

    void Start()
    {
        HPBar = Instantiate(PrefHPBar, HPCanvas.transform).GetComponent<RectTransform>();
    }

    void FixedUpdate()
    {
        Vector3 HPBarPos = Camera.main.WorldToScreenPoint(new Vector3(transform.position.x, transform.position.y + 1.7f, 0));
        HPBar.position = HPBarPos;
    }
}
