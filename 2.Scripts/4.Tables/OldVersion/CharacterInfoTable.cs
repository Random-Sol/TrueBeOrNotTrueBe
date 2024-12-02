using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterInfoTable : TableBase
{
    public enum Index  // 123 인덱스, 010203 resname, enemy... type
    {
        Index,
        PrefabName,
        CharName,
        Personality,
        Att,
        Def,
        HP,
        Exp,

        Count
    }

    public override void Load(string _Data)
    {
        base.Load(_Data);

        string[] records = _Data.Split("\r\n"); //데이터 한줄씩끊기  보이진않지만 맨끝에 \r이이 남을 수 있음 compare할때문제
        for (int n = 0; n < records.Length; n++)
        {
            string[] datas = records[n].Split(",");
            for (int m = 0; m < datas.Length; m++)
            {
                Index id = (Index)m;
                Add<ResEffectTable>(datas[0], id.ToString(), datas[m]);
            }
        }
    }
}
