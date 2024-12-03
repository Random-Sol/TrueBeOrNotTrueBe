using DefineEnums;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal.Profiling.Memory.Experimental.FileFormat;
using UnityEngine;

public abstract class Factory
{
    protected eGAMEOBJECTTYPE gameObjectType;



    public virtual eGAMEOBJECTTYPE FactoryType(eGAMEOBJECTTYPE _Type)
    {
        switch (_Type)
        {
            case eGAMEOBJECTTYPE.eGAMEOBJECTTYPE_PLATER:
                break;
            case eGAMEOBJECTTYPE.eGAMEOBJECTTYPE_MONSTER:
                break;

        }
        return _Type;
    }


}
// 팩토리 패턴 나중에 몹의 종류를 늘릴때 사용해보기로 하는중
// 일정규칙에의해 작동되는 패턴들은 상속구조로 사용되야 사용한다.
// 매니저에서 생성할때 써야한다. 
// 공부더해야한다.