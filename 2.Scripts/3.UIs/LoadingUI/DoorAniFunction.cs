using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DefineEnums;

public class DoorAniFunction : MonoBehaviour
{
    UILoaddingWindow Window;
    public void InitData(UILoaddingWindow wnd)
    {
        Window = wnd;
    }
    public void CloseEvent()
    {
        Window.ClosedDoor();
    }
    public void OpenEvent()
    {
        Window.OpenedDoor();
    }
}
