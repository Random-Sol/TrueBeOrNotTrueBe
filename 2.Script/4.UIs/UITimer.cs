using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UITimer : MonoBehaviour
{
    [SerializeField] Text TEXTSEC;
    [SerializeField] Text TEXTMSEC;


    void Start()
    {
        
    }


    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void Open(float _Time)
    {
        StartCoroutine(SetTimer(_Time));
    }

    IEnumerator SetTimer(float _LimitTime)
    {
        WaitForSeconds sec = new WaitForSeconds(Time.deltaTime);

        while (_LimitTime >= 0)
        {
            int SGametime = (int)_LimitTime;
            int MGametime = (int)((_LimitTime - SGametime) * 100);

            TEXTSEC.text = SGametime.ToString();
            TEXTMSEC.text = (MGametime < 10) ? "0" + MGametime.ToString() : MGametime.ToString();
            _LimitTime -= Time.deltaTime;
            yield return sec;
        }

        yield return null;
    }
}
// 유니티에디터에 연결되는 모든건 대문자
// 첫문자 대문자는 내부에서 생성해서 사용한다.
// 함수를 이용할때는 _를 붙인다.
// yield return new waitforsencond(*) 는* 이후 시간 에 다시 돌아가도록 
