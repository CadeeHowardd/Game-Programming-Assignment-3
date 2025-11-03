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
            stateMachine.SwitchState(new EnemyIdleState(stateMachine));
            return;
        }

        if (stateMachine.NavMeshAgent != null && stateMachine.NavMeshAgent.isOnNavMesh)
        {
            Vector3 playerPos = stateMachine.Player.transform.position;
            stateMachine.NavMeshAgent.SetDestination(playerPos);

            Vector3 desired = stateMachine.NavMeshAgent.desiredVelocity;
            desired.y = 0f;

            // Move body and keep agent synced (handled in base Move)
            Move(desired, deltaTime);

            // Face the player
            FacePlayer();

            // Drive animator blend (Idle↔Walk/Run) by speed
            if (stateMachine.Animator != null)
            {
                stateMachine.Animator.SetFloat(SpeedHash, desired.magnitude);
            }
        }
        else
        {
            stateMachine.SwitchState(new EnemyIdleState(stateMachine));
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
