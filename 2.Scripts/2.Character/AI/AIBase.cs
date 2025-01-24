using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;


public abstract class AIBase : MonoBehaviour // MonoBehaviour를 쓸땐 이걸 유니티에서 사용한다. // 유한상태기계FSM 상태패턴
{
    public enum eANITYPECHAR
    {
        eANITYPECHAR_IDLE,
        eANITYPECHAR_WALK,
        eANITYPECHAR_RUN,
        eANITYPECHAR_ATTACK, // 따로나중에 내부파라메터로 컨트롤
        eANITYPECHAR_RELOAD,
        eANITYPECHAR_JUMP,
        eANITYPECHAR_SKILL1,
        eANITYPECHAR_DEATH = 50
    }

    // 제어정보
    //protected float WalkSpeed;
    //protected float RunSpeed;

    // 참조정보
    protected Player PlayerObj;
    protected Monster MonsterObj;
    protected Animator AniController;
   
    public Animator Animator { get { return AniController; } }

    protected eANITYPECHAR NowAniType = eANITYPECHAR.eANITYPECHAR_IDLE;

    public abstract void Init();



    public virtual void UpdateAI()
    {
        switch (NowAniType)
        {
            case eANITYPECHAR.eANITYPECHAR_IDLE:
                Idle();
                break;
            case eANITYPECHAR.eANITYPECHAR_WALK:
                Walk();
                break;
            case eANITYPECHAR.eANITYPECHAR_RUN:
                Run();
                break;
            case eANITYPECHAR.eANITYPECHAR_ATTACK:
                Attack();
                break;
            case eANITYPECHAR.eANITYPECHAR_RELOAD:
                Reload();
                break;
            case eANITYPECHAR.eANITYPECHAR_SKILL1:
                Reload();
                break;
            case eANITYPECHAR.eANITYPECHAR_DEATH:
                Death();
                break;
        }
        ChangeAniStateFromType(NowAniType);
    }

    protected void ChangeAniStateFromType(eANITYPECHAR _Type) // 상태는 enum으로 정의
    {
        if (NowAniType == _Type) 
            return;

        AniController.SetInteger("AniState", (int)_Type);
        NowAniType = _Type;
    }

    // 상태
    protected virtual void Idle() { }
    protected virtual void Walk() { }
    protected virtual void Run() { }
    protected virtual void Attack() { }
    protected virtual void Reload() { }
    protected virtual void SKILL1() { }
    protected virtual void Death() { }

    // 무브를 뺼려면 어떻게 해야하지???

    // Hiiting 중복 메소드가 있는데 상속하고싶은데 매개변수가 달라서 abstract 오버라이드는 안되고 오버로딩으로 여기서 정의를 해야하나? 아니면 상속이 불가하나?

}
// 일단 AI는 이동과, 전투 까지 관여 스킬같은건 전략패턴으로 플레이어에서 

// 상태패턴 FXM 유한상태기계 
// 배열은 숫자가 정해져있을때
// Sort((A, B) => A.atk.CompareTo(B)); // 람다식 
// Reverse()
// 아틀라스의 함정 너무크면 오히려 너무 오래걸린다.
// 아틀라스도 공부 더 해야됨
// 쓰는이유 패치 
// 지금처럼 쓰는거는 빌드를 해야 적용할수 있다. 코드로 받아오면 패치로 할 수 있다.
// 패치랑 빌드는 다르다.
// 깃 허브? 유틸리티 깃이란 무엇인가
// 깃쓰는법부터 익힌다. 저장소를 만들고 데이터 넣는거까지 해보고 와야한다. 깃 허브란 서버.
// 머지 데이터 관리
// 우선순위 깃 << 언제부터 관리했는지 볼 수 있다.
// static은  1. 언제 생성되는지 알수없다. 생성의 순서 순서에의해서 에러가나올수도있다. 2. 마이크로소프트사에서 공식적으로 문제가있다라고 선언함.

// 많은것을 생성할때는 new말고 재활용을해야한다.  재활용할때는 List 조건에 따라 다르긴 하다. 
// Stack<Character> stack = new Stack<Character>(); // stack은 UI같은거 띄울때 쓴다.
// 거의 안쓰긴하는데 쓰긴쓴다. 선입 후출 편의점에서 (Queue)선입선출(입력같은거 생각하자면 선입력커맨드같은거)의 반대 //서버 데이터는 Queue로 데이터 처리를 한다.
// 

// https://dongsik-blog.tistory.com/101 csv파일 공부
// fieldofview 써서 연출 효과 넣기
// 소스트리공부 소스트리는 제한이 조금있다.

// 이펙트는 스킬 범위가 크지않은것들 짧게 적용되고 사라지는 것들
// 파티클은 되게 광범위한 범위에 적용되는 것들 ex 눈 비 안개 아트에서 만듬
// 버텍스 - 메쉬
// 파티클시스템은 기본적으로 2D 그걸 3D에 적용시켜주는게 랜더러에 빌보드- 카메라방향에따라 돌려준다.