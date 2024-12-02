using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static DefineEnums;

public class DefineStructures : MonoBehaviour
{
    public struct GenrateInfo
    {
        public INSECTTYPE Type;
        public int GenRate;
        public int Point;

        public GenrateInfo(INSECTTYPE _Type, int _Rate = 100)
        {
            Type = _Type;
            Point = GameStaticInfo.GetIndividualScoreFromType(_Type);
            GenRate = _Rate;
        }
    }



    public class StageInfo
    {
        public int Number;
        public string Name;
        public float Time;
        public int InscetTypeCount;
        public GenrateInfo[] Types;


        public StageInfo(int _Num, string _Name, float _Time, params GenrateInfo[] _Types)
        {
            Number = _Num;
            Name = _Name;
            Time = _Time;
            InscetTypeCount = _Types.Length;
            Types = new GenrateInfo[InscetTypeCount];
            Array.Copy(_Types, Types, InscetTypeCount);

        }
    }

    public static class GameStaticInfo
    {
        static int[] _individualScores = { 7 };

        public static int GetIndividualScoreFromType(INSECTTYPE type)
        {
            return _individualScores[(int)type];
        }

    }
}
