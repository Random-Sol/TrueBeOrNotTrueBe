//using DefineEnums;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public abstract class ItemBase // 추상(가상)클래스
//{
//    public eITEM Type;
    
//    int Durability;

//    public abstract void InitType(); // 추상(가상)클래스  크게 분류하면 abstract = virtual 사용방식이다름 // abstract 는 선언만 선언한건 참조한 클래스에서는 꼭 선언해야함


//    public virtual void SetType(eITEM _Type) // virtual는 선택이고 abstract 강제로 써야한다.
//    {
//        Type = _Type;
//    }

//}

//public class ItemNormal : ItemBase
//{
//    public override void InitType() // 구현할때는 override
//    {
//        Type = eITEM.eITEM_NORMAL;
//    }

//    public override void SetType(eITEM _Type)
//    {
//        base.SetType(_Type); // base. = 부모의 함수를 실행시키겠다라는 의미
//    }
//}

//public class ItemEquip : ItemBase
//{
//    public override void InitType()
//    {
//        Type = eITEM.eITEM_EQUIP;
//    }

//    public override void SetType(eITEM _Type)
//    {
//        base.SetType(_Type);
//    }

//}
//// 오버라이드랑 오버로딩 차이점 구분해야됨
////ItemBase item = new ItemBase(); 

////ItemNormal normal = new ItemNormal();

////item = normal;

//// 부모에서 자식을 캐스팅하는것은 가능은 하다. 부모클라스에 같은 메모리를 사용하는 것이 있으면 가능 

//// 왜 awke에서 불규칙한 실행이 이루어질까 멀티스레드 공부