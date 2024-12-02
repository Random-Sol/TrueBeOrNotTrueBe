using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Factory : MonoBehaviour
{
    public CharacterBase FactoryP(eCHARACTER _Type)
    {
        CharacterBase character = null;

        switch (_Type)
        {
            case eCHARACTER.eCHARACTER_PLATER:
                character = new Player();
                break;
            case eCHARACTER.eCHARACTER_MONSTER:
                character = new Monster();
                break;
          
        }

        return character;
    }
}
// 팩토리 패턴 나중에 몹의 종류를 늘릴때 사용해보기로 하는중
// 일정규칙에의해 작동되는 패턴들은 상속구조로 사용되야 사용한다.
// 매니저에서 생성할때 써야한다. 
// 공부더해야한다.