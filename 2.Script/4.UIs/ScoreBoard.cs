using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DefineEnums;
using UnityEngine.UI;

public class ScoreBoard : MonoBehaviour
{
    [SerializeField] Image Icon;
    [SerializeField] Text TextCounting;
    [SerializeField] Text TexScore;

    int Score;

    public int _getScore
    {
        get { return Score; }
    }

    public void InitData(Sprite _Icon, INSECTTYPE Type, int count)
    {
        Icon.sprite = _Icon;
        TextCounting.text = count.ToString();
        Score = count * 7;
        TexScore.text = Score.ToString();
    }
}
