using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class ObjFatory
{
    public abstract GameObject CreateObj(int _CharIndex, string _Name, int _Count = 1);

}
