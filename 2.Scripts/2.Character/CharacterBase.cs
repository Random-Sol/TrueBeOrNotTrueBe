using DefineEnums;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class CharacterBase : MonoBehaviour
{
    protected string Name;
    protected int Hp;
    protected int Atk;
    protected int Def;
    protected int NowHP; 
    public bool IsDead { get; set; }
    
    public abstract float HpRate { get; }
    public abstract string MyName { get; }
    public abstract int FinishedDamage { get;  }
    public abstract int FinishedDefence { get ; }

    public abstract int CharNowHP { get; set; }



    public virtual void InitStart()
    {
        Name = "이름 없음";
        Hp = 100;
        Atk = 10;
        Def = 2;
    }


}
// 프라이빗은 상속에서 넘겨주지않고 가지고 있는것
// Acotor - CharBase - Player  - MyPlayer
//                   - Monster - BossMonster
//                   - Pet     
//                   - Npc

//        - Bullet   - Diect
//                   - Curb
//        - GameObj
// 이것이 추구해야할 기본구조
// 상속구조를 활용하기 위해서 쓰는게 패턴
// 전략패턴
// 구조적 설계(중요)
// 상속구조 짜는법 2가지
// 1. 위에서부터 밑으로 구조를 잡는방식
// 2. 맨밑에서부터 위로가는 구조 방식
// CSV파일
// 백터공부

// 유니티 에디터 실행순서
// 순서대로 awke는 누가먼저 들어올지 모름 start에서 관리를 해줘야한다.