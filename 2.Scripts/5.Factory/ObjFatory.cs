using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ObjFatory
{
    public abstract GameObject CreateObj(int _CharIndex, string _Name, int _Count = 1);

    public abstract void SetObject(GameObject _Obj, int _Index, int _Count = 1, Transform _Parent = null);

    public abstract GameObject GetObject(string _Name, int _Index);


}
