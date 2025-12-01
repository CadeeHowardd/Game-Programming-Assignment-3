using UnityEngine;

public class EnemyPatrollingState : EnemyBaseState
{
    readonly int SpeedHash = Animator.StringToHash("Speed");

    public EnemyPatrollingState(EnemyStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        if (stateMachine.NavMeshAgent != null)
        {
            stateMachine.NavMeshAgent.isStopped = false;
            stateMachine.NavMeshAgent.speed = stateMachine.MovementSpeed * 0.5f;
        }

        MoveToNextPatrolPoint();
    }

    public override void Tick(float deltaTime)
    {
        if (IsInChaseRange())
        {
            stateMachine.SwitchState(new EnemyChasingState(stateMachine));
            return;
        }

        if (stateMachine.NavMeshAgent != null &&
            stateMachine.NavMeshAgent.isOnNavMesh &&
            !stateMachine.NavMeshAgent.pathPending &&
            stateMachine.NavMeshAgent.remainingDistance <= stateMachine.NavMeshAgent.stoppingDistance + 0.1f)
        {
            MoveToNextPatrolPoint();
        }

        Move(stateMachine.NavMeshAgent.desiredVelocity, deltaTime);

        if (stateMachine.Animator != null)
        {
            stateMachine.Animator.SetFloat(SpeedHash, stateMachine.NavMeshAgent.desiredVelocity.magnitude);
        }
    }

    public override void Exit()
    {
        if (stateMachine.NavMeshAgent != null && stateMachine.NavMeshAgent.isOnNavMesh)
        {
            stateMachine.NavMeshAgent.ResetPath();
        }
    }

    private void MoveToNextPatrolPoint()
    {
        if (stateMachine.PatrolPoints == null || stateMachine.PatrolPoints.Length == 0) return;

        stateMachine.CurrentPatrolIndex = (stateMachine.CurrentPatrolIndex + 1) % stateMachine.PatrolPoints.Length;
        Vector3 targetPosition = stateMachine.PatrolPoints[stateMachine.CurrentPatrolIndex].position;

        if (stateMachine.NavMeshAgent != null && stateMachine.NavMeshAgent.isOnNavMesh)
        {
            stateMachine.NavMeshAgent.SetDestination(targetPosition);
        }
    }
}