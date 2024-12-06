using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DefineEnums
{
    public enum ePLAYERTYPE
    {
        ePLAYERTYPE_GUNNER          = 1,
    }

    public enum eMONSTERTYPE
    {
        eMONSTERTYPE_ZOMBIE1        = 1,
        eMONSTERTYPE_MUTANT
    }

    public enum eANITYPECHAR
    {
        eANITYPECHAR_IDLE,
        eANITYPECHAR_WALK,
        eANITYPECHAR_RUN,
        eANITYPECHAR_ATTACK, // 따로나중에 내부파라메터로 컨트롤
        eANITYPECHAR_RELOAD,
        eANITYPECHAR_JUMP,
        eANITYPECHAR_DEATH = 50
    }

    public enum eHITPOSTYPE
    {
        HITPOSTYPE_HEAD,
        HITPOSTYPE_BODY
    }

    public enum ePERSONALITYTYPE
    {
        ePERSONALITYTYPE_EXCITED = 10,
        ePERSONALITYTYPE_IMPATIENT = 25,
        ePERSONALITYTYPE_ORDINARY = 55,
        ePERSONALITYTYPE_RELAXED = 75,
        ePERSONALITYTYPE_LAZY = 90,
    }

    public enum eGAMEOBJECTTYPE
    {
        eGAMEOBJECTTYPE_PLATER,
        eGAMEOBJECTTYPE_MONSTER,

    }

    public enum eROAMMINGTYPE
    {
        eROAMMINGTYPE_RANDOMINDEX = 0,        // 임의의 위치로 이동
        eROAMMINGTYPE_INORDERROOP,                    // 순서대로 반복해서 이동
        eROAMMINGTYPE_INORDERONE,                     // 순서대로 한번만 이동
        eROAMMINGTYPE_BACKNFORTH                      // 순서대로 갔다가 반대로 오는 이동 1 - 7 - 1 
    }

    public enum eSCENENAME
    {
        eSCENENAME_INGAMESCENE,
    }

    public enum eGAMEPROGTYPE
    {
        eGAMEPROGTYPE_KILLCOUNT,
        eGAMEPROGTYPE_SURVIVAL,
        eGAMEPROGTYPE_BOSSKILL
    }

    public enum eINGAMESTATE
    {
        eINGAMESTATE_INITIALIZE,
        eINGAMESTATE_MAPEXAMINECAMERA, // 카메라로 맵을 훑어보는 액션을 설정
        eINGAMESTATE_READY,
        eINGAMESTATE_START,
        eINGAMESTATE_PLAY,
        eINGAMESTATE_INTERMISSION, // 플레이하다가 한상황을 완료하면 다음 장소로 이동하는것을 설정 완료하면 다시 플레이로
        eINGAMESTATE_END,
        eINGAMESTATE_RESULT,
    }

    public enum InGameUIName
    {
        UIInGameMain,

        box,
        MiniInfoBox,
        StateMessageBox,
        TimerBox,
        UIPaused,


        window,
        MiniMapWindow,

        MaxCount,
    }
    public enum TableName
    {
        ResEffectTable,
        CharacterInfoTable,
        LevelUPInfoTable,
        UIPrefabTable,
        StageInfoTalbe,
    }

    public enum RecPrefabType
    {
        Effect,
        Character,
        UI,
    }

    public enum EffectType
    {
        EnemyHit        = 0,
        MapHit,
        TerrainTopographical
    }

    public enum eINGAMEUINAME
    {
        eINGAMEUINAME_UIINGAMEMAIN,

        eINGAMEUINAME_BOX,
        eINGAMEUINAME_MINIINFOBOX,
        eINGAMEUINAME_STATEMESSAGEBOX,
        eINGAMEUINAME_TIMERBOX,

        eINGAMEUINAME_WINDOW,
        eINGAMEUINAME_MINIMAPWINDOW,
        eINGAMEUINAME_UIPAUSED,

        eINGAMEUINAME_MAXCOUNT,
    }

    public enum eTABLENAME
    {
        eTABLENAME_RESEFFECTTABLE,
        eTABLENAME_CHARACTERINFOTABLE,
        eTABLENAME_LEVELUPINFOTABLE,
        eTABLENAME_UIPREFABTABLE,
        eTABLENAME_STAGEINFOTALBE,
    }

    public enum eRECPREFABTYPE
    {
        eRECPREFABTYPE_EFFECT,
        eRECPREFABTYPE_CHARACTER,
        eRECPREFABTYPE_UI,
    }

    public enum eEFFECTTYPE
    {
        eEFFECTTYPE_ENEMYHIT = 0,
        eEFFECTTYPE_MAPHIT,
        eEFFECTTYPE_TERRAINTOPOGRAPHICAL
    }

    public enum eSTAT
    {
        eSTAT_HP,
        eSTAT_ATK,
        eSTAT_DEF,
        eSTAT_RATE,
        eSTAT_END
    }

    public enum eCHARACTER
    {
        eCHARACTER_PLATER               = 1,
        eCHARACTER_MONSTER,
        eCHARACTER_BOSSMONSTER,
        eCHARACTER_END
    }

    public enum eITEM
    {
        eITEM_NORMAL,
        eITEM_EQUIP,
        eITEM_QUEST,
        eITEM_END,
    }

    public enum eBGMCLIPNAME
    {
        TITLEINTRO,
        GAMEPLAY,

        MAX_COUNT
    }

    public enum eSFXCCLIPNAME
    {
        DEAD,

        MAX_COUNT
    }


}
