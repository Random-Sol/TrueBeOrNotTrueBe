using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DefineEnums;

public class DefineInfo : MonoBehaviour
{
    public INSECTTYPE Type;
    public int GenRate;
    public int Point;

    public void GenrateInfo(INSECTTYPE _Type, int _Rate = 100)
    {
        Type = _Type;
        //Point = GameStaticInfo.GetIndividualScoreFromType(_Type);
        GenRate = _Rate;
    }
    


    public int Number;
    public string Name;
    public float Time;
    public int InscetTypeCount;
    //public GenrateInfo[] Types;


    //public void StageInfo(int _Num, string _Name, float _Time, params GenrateInfo[] _Types)
    //{
    //    Number = _Num;
    //    Name = _Name;
    //    Time = _Time;
    //    InscetTypeCount = _Types.Length;
    //    Types = new GenrateInfo[InscetTypeCount];
    //    Array.Copy(_Types, Types, InscetTypeCount);

    //}
    

    //public static class GameStaticInfo
    
        static int[] _individualScores = { 7 };

        public static int GetIndividualScoreFromType(INSECTTYPE type)
        {
            return _individualScores[(int)type];
        }

    
}
