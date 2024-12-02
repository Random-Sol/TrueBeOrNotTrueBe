using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DefineEnums
{
    public enum SCEENETYPE
    {
        SCEENETYPE_TitleScene,
        SCEENETYPE_InGameScene
    }

    public enum EGAMESTATE
    {
        EGAMESTATE_None,
        EGAMESTATE_Play,
        EGAMESTATE_Result
    }

    public enum INSECTTYPE 
    {
        INSECTTYPE_YellowSpider,

        INSECTTYPE_Max_Count,
    }

    public enum UITYPE
    {
        UITYPE_Timer,
        UITYPE_HP_Bar,
        UITYPE_KillInfoBar,
        UITYPE_KillCountingBox,
        UITYPE_TitleBox,
        UITYPE_Boardbar,


        UITYPE_ResultWindow,

        UITYPE_Max_Count
    }

    public enum DIRECTION
    {
        DIRECTION_LEFT,
        DIRECTION_FRONT,
        DIRECTION_RIGHT,
    }
}
