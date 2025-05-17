
using UnityEngine;
using UnityEngine.AI;

public abstract class AICombatBase : AIBase
{
    [Header("Combat Settings")]
    [SerializeField] protected float WalkSpeed = 1f;
    [SerializeField] protected float RunSpeed = 4.5f;
    [SerializeField] protected float AttackDistance = 2.5f;
    [SerializeField] protected float MaxWaitTime = 12f;
    [SerializeField] protected float MinWaitTime = 4.2f;

    protected NavMeshAgent NavAgent;
    protected Transform TargetPlayer;
    protected float DistanceToPlayer;
    protected bool IsDeadAct;
    protected float NowWaitTime;

    public override void Init()
    {
        NavAgent = GetComponent<NavMeshAgent>();
        TargetPlayer = Shared.SharedIngameManager.PlayerObj.transform;
        MonsterObj = GetComponent<Monster>();
    }

    protected override void UpdateAI()
    {
        base.UpdateAI();
        if (TargetPlayer != null)
        {
            DistanceToPlayer = Vector3.Distance(transform.position, TargetPlayer.position);
        }
    }

    protected virtual void MoveToTarget(Vector3 targetPosition, float speed, float stoppingDistance)
    {
        NavAgent.speed = speed;
        NavAgent.stoppingDistance = stoppingDistance;
        NavAgent.SetDestination(targetPosition);
    }
}
