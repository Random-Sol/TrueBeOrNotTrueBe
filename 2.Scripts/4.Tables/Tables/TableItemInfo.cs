using System;
using System.Collections.Generic;
using System.Diagnostics;

public class TableItemInfo : TableDataBase
{
    [Serializable]
    public class Info
    {
        public int Idx;
        public string ItemName;
        public string IconName;
        public int MaxStack;
        public int ItemType;
        public string Description;
        public bool IsStackable;
    }

    public Dictionary<int, Info> Dictionary = new Dictionary<int, Info>();

    public Info Get(int _Idx)
    {
        if (Dictionary.ContainsKey(_Idx))
            return Dictionary[_Idx];

        return null;
    }

    //
    public Info GetByName(string _ItemName) // ¿Ã∏ß¿∏∑Œ æ∆¿Ã≈€ ≈∏¿‘∞˙ ¿Œµ¶Ω∫ √£±‚¿ß«ÿ
    {
        foreach (var item in Dictionary.Values)
        {
            if (item.ItemName == _ItemName)
                return item;
        }
        return null;
    }
    //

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

            Dictionary.Add(info.Idx, info); // ø©±‚º≠ ¡÷Ω≈ ≈∞Øì(idx∞° 1¿Ãø©º≠ ¡ﬂ∫πµ» ≈∞∞™¿∏∑Œ≥™øÕº≠ ø¿∑˘∞° ≥™ø‘æ˙¥Ÿ. ¡÷Ω≈ ∆ƒ¿œ¿Œµ• ø÷...?)
        }
    }

    protected bool Read(CSVReader _Reader, Info _Info, int _Row, int _Col)
    {
        if (_Reader.reset_row(_Row, _Col) == false)
            return false;

        _Reader.get(_Row, ref _Info.Idx);
        _Reader.get(_Row, ref _Info.ItemName);
        _Reader.get(_Row, ref _Info.IconName);
        _Reader.get(_Row, ref _Info.MaxStack);
        _Reader.get(_Row, ref _Info.ItemType);
        _Reader.get(_Row, ref _Info.Description);
        _Reader.get(_Row, ref _Info.IsStackable);

        return true;
    }
}
