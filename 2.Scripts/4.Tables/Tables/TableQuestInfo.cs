using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TableQuestInfo : TableDataBase
{
    [Serializable]
    public class Info
    {
        public int Index;
        public int StageNum;
        public int QusetType;
        public string QuestName;
        public int QuestObjectives;
    }

    public Dictionary<int, Info> Dictionary = new Dictionary<int, Info>();

    public Info Get(int _Idx)
    {
        if (Dictionary.ContainsKey(_Idx))
            return Dictionary[_Idx];

        return null;
    }

    public List<Info> GetQuestsFromStage(int _StageNum) // num으로 퀘스트 받아오기
    {
        List<Info> stageQuests = new List<Info>();
        foreach (KeyValuePair<int, Info> kvp in Dictionary)
        {
            Info quest = kvp.Value;
            if (quest.StageNum == _StageNum && quest.Index == kvp.Key)
            {
                stageQuests.Add(quest);
            }
        }
        return stageQuests;
    }

    //public void Init_Binary(string _Name)
    //{
    //    Load_Binary<Dictionary<int, Info>>(_Name, ref Dictionary);
    //}

    //public void Save_Binary(string _Name)
    //{
    //    Save_Binary(_Name, Dictionary);
    //}

    public void Init_CSV(string _Name, int _Row, int _Col) //row는 가로줄 시작지점// col도 시작지점을 설절
    {
        CSVReader reader = GetCSVReader(_Name);

        for (int row = _Row; row < reader.row; ++row)
        {
            Info info = new Info();

            if (Read(reader, info, row, _Col) == false)
                break;

            Dictionary.Add(info.Index, info);
        }
    }

    protected bool Read(CSVReader _Reader, Info _Info, int _Row, int _Col)
    {
        if (_Reader.reset_row(_Row, _Col) == false)
            return false;

        _Reader.get(_Row, ref _Info.Index);
        _Reader.get(_Row, ref _Info.StageNum);
        _Reader.get(_Row, ref _Info.QusetType);
        _Reader.get(_Row, ref _Info.QuestName);
        _Reader.get(_Row, ref _Info.QuestObjectives);


        return true;
    }
}
