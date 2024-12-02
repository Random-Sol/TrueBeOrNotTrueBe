using System;
using System.Collections.Generic;
using System.Diagnostics;

public class TableMonsterInfo : TableDataBase
{
    [Serializable]
    public class Info
    {
        public int Index;
        public int MonNumber;
        public string PrefabName;
        public string CharName;
        public string Personality;
        public int Att;
        public int Def;
        public int HP;
        public int Exp;
    }

    public Dictionary<int, Info> Dictionary = new Dictionary<int, Info>();

    public Info Get(int _Idx)
    {
        if (Dictionary.ContainsKey(_Idx))
            return Dictionary[_Idx];

        return null;
    }

    //public void Init_Binary(string _Name)
    //{
    //    Load_Binary<Dictionary<int, Info>>(_Name, ref Dictionary);
    //}

    //public void Save_Binary(string _Name)
    //{
    //    Save_Binary(_Name, Dictionary);
    //}

    public void Init_CSV(string _Name, int _Row, int _Col) //row¥¬ ∞°∑Œ¡Ÿ Ω√¿€¡ˆ¡°// colµµ Ω√¿€¡ˆ¡°¿ª º≥¿˝
    {
        CSVReader reader = GetCSVReader(_Name);

        for (int row = _Row; row < reader.row; ++row)
        {
            Info info = new Info();

            if (Read(reader, info, row, _Col) == false)
                break;

            Dictionary.Add(info.Index, info); // ø©±‚º≠ ¡÷Ω≈ ≈∞Øì(idx∞° 1¿Ãø©º≠ ¡ﬂ∫πµ» ≈∞∞™¿∏∑Œ≥™øÕº≠ ø¿∑˘∞° ≥™ø‘æ˙¥Ÿ. ¡÷Ω≈ ∆ƒ¿œ¿Œµ• ø÷...?)
        }
    }

    protected bool Read(CSVReader _Reader, Info _Info, int _Row, int _Col)
    {
        if (_Reader.reset_row(_Row, _Col) == false)
            return false;

        _Reader.get(_Row, ref _Info.Index);
        _Reader.get(_Row, ref _Info.MonNumber);
        _Reader.get(_Row, ref _Info.PrefabName);
        _Reader.get(_Row, ref _Info.CharName);
        _Reader.get(_Row, ref _Info.Personality);
        _Reader.get(_Row, ref _Info.Att);
        _Reader.get(_Row, ref _Info.Def);
        _Reader.get(_Row, ref _Info.HP);
        _Reader.get(_Row, ref _Info.Exp);

        return true;
    }
}
