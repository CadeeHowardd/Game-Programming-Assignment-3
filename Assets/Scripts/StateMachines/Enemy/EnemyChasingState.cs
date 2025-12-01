using UnityEngine;

public class EnemyChasingState : EnemyBaseState
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    public EnemyChasingState(EnemyStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        if (stateMachine.NavMeshAgent != null)
        {
            stateMachine.NavMeshAgent.isStopped = false;
            stateMachine.NavMeshAgent.speed = stateMachine.MovementSpeed;
            stateMachine.NavMeshAgent.stoppingDistance = stateMachine.AttackRange;
        }
    }

    public override void Tick(float deltaTime)
    {
        if (stateMachine.Player == null || !IsInChaseRange())
        {
            if (stateMachine.PatrolPoints != null && stateMachine.PatrolPoints.Length >= 2)
            {
                stateMachine.SwitchState(new EnemyPatrollingState(stateMachine));
            }
            else
            {
                stateMachine.SwitchState(new EnemyIdleState(stateMachine));
            }
            return;
        }

        if (IsInAttackRange())
        {
            stateMachine.SwitchState(new EnemyAttackingState(stateMachine));
            return;
        }

        if (stateMachine.NavMeshAgent != null && stateMachine.NavMeshAgent.isOnNavMesh)
        {
            Vector3 playerPos = stateMachine.Player.transform.position;
            stateMachine.NavMeshAgent.SetDestination(playerPos);

            Vector3 desired = stateMachine.NavMeshAgent.desiredVelocity;
            desired.y = 0f;

            Move(desired, deltaTime);
            FacePlayer();

            if (stateMachine.Animator != null)
            {
                stateMachine.Animator.SetFloat(SpeedHash, desired.magnitude);
            }
        }
    }

    public override void Exit()
    {
        if (stateMachine.NavMeshAgent != null && stateMachine.NavMeshAgent.isOnNavMesh)
        {
            stateMachine.NavMeshAgent.ResetPath();
            stateMachine.NavMeshAgent.velocity = Vector3.zero;
        }

        if (stateMachine.Animator != null)
        {
            stateMachine.Animator.SetFloat(SpeedHash, 0f);
        }
    }
}