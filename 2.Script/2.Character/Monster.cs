using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static DefineEnums;

public class Monster : CharacterInfoBase
{
    [SerializeField] INSECTTYPE INSECTTYPETYPE;
    [SerializeField] float MoveSpeed = 4;
    [SerializeField] float RotAngle = 45;
    [SerializeField] float TimeToChange = 0.2f;
    [SerializeField] float StartTime = 0.5f;

    public float HPRate { get { return (float)NowHP / HP; } }
    public override string MyName { get { return Name; } }
    public override int FinishedDamage { get { return Att; } }
    public int FinishedDefence { get { return Def; } }

    //
    int HP;
    int Def;
    int NowHP;
    //

    bool IsDead;
    Animator AniController;

    Camera MainCamera;



    void Awake()
    {
        IsDead = false;
        AniController = GetComponent<Animator>();
        MainCamera = Camera.main;
        InvokeRepeating("ChangeDirection", StartTime, TimeToChange);
    }

    void HoldDownBug()
    {
        IsDead = true;
        AniController.SetBool("IsDead", true);
        CancelInvoke("ChangeDirection");
        GetComponent<CircleCollider2D>().enabled = false;
        Destroy(gameObject, 1.5f);
        Shared.SharedInGameManager.AddKillCount(INSECTTYPETYPE);
    }

    void FixedUpdate()
    {
        if (IsDead)
        {
            return;
        }
        transform.Translate(Vector3.up * MoveSpeed * Time.deltaTime);
    }

    void OnMouseDown()
    {
        HoldDownBug();
        if (IsDead)
        {
            GetComponent<CircleCollider2D>().enabled = false;
            Destroy(gameObject, 1.5f);
        }
    }

    void ChangeDirection()
    {
        Vector3 viewPos = MainCamera.WorldToViewportPoint(transform.position);
        
        float angle = 0;
        int dir = Random.Range((int)DIRECTION.DIRECTION_LEFT, (int)DIRECTION.DIRECTION_RIGHT);
        switch (dir)
        {
            case (int)DIRECTION.DIRECTION_LEFT: 
                angle = -RotAngle;
                break;
            case (int)DIRECTION.DIRECTION_RIGHT: 
                angle = RotAngle;
                break;
        }
        transform.Rotate(0, 0, angle);

        if (viewPos.x < 0 || viewPos.x > 1 || viewPos.y < 0 || viewPos.y > 1)
        {
            transform.position = new Vector3(viewPos.x / 2, viewPos.y / 2, 0);
        }
    }
}
