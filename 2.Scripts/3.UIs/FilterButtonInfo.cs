using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FilterButtonInfo
{
    public Button Button;
    public int FilterType;

    public FilterButtonInfo(Button _Button, int _Type)
    {
        Button = _Button;
        FilterType = _Type;
    }
}
