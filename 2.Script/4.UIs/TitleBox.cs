using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TitleBox : MonoBehaviour
{
    [SerializeField] Text TxtGlisten;
    [SerializeField] Text TxtMessage;

    float ColorChangeTime = 1f;
    float ChangeWaitTime = 0.3f;
    int ChangeCount = 4;
    bool IsChange = false;
    bool IsDone;
    float PassTime = 0;
    int NowIndex = 0;


    float FlickerTime = 0.4f;
    float CheckTime;


    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void Open()
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        PassTime = 0;
        NowIndex = 0;

        TxtGlisten.CrossFadeColor(Color.yellow, 0.1f, true, true);
        IsDone = false;

        StartCoroutine(TextGlisten());
    }

    IEnumerator TextGlisten()
    {
        WaitForSeconds deltatime = new WaitForSeconds(Time.deltaTime);
        while (!IsDone)
        {
            if (Input.GetButtonDown("Fire1") || Input.GetButtonDown("Fire2"))
            {
                IsDone = true;
                break;
            }
            CheckTime += Time.deltaTime;
            if (CheckTime >= FlickerTime)
            {
                CheckTime = 0;
                TxtMessage.gameObject.SetActive(!TxtMessage.gameObject.activeSelf);
            }

            if (IsChange)
            {
                PassTime += Time.deltaTime;
                if (PassTime >= ColorChangeTime)
                {
                    PassTime = 0;
                    IsChange = false;
                }
            }
            else
            {
                PassTime += Time.deltaTime;
                if (PassTime >= ChangeWaitTime)
                {
                    PassTime = 0;
                    IsChange = true;

                    if (++NowIndex >= ChangeCount)
                    {
                        NowIndex = 0;
                    }
                    switch (NowIndex)
                    {
                        case 0:
                            TxtGlisten.CrossFadeColor(Color.yellow, ColorChangeTime, true, true);
                            break;
                        case 1:
                            TxtGlisten.CrossFadeColor(Color.green, ColorChangeTime, true, true);
                            break;
                        case 2:
                            TxtGlisten.CrossFadeColor(Color.cyan, ColorChangeTime, true, true);
                            break;
                        case 3:
                            TxtGlisten.CrossFadeColor(Color.blue, ColorChangeTime, true, true);
                            break;
                    }
                }
            }
            yield return deltatime;
        }
        if (IsDone)
        {
            Shared.SharedTitleSceneManager.StartGame();
            yield return null;
        }

        yield return null;
    }    

}
