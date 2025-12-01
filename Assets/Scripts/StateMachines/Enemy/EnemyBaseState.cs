using UnityEngine;

public abstract class EnemyBaseState : State
{
    protected EnemyStateMachine stateMachine;
    protected const float CrossFadeDuration = 0.1f;

    public EnemyBaseState(EnemyStateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    protected bool IsInChaseRange()
    {
        if (stateMachine.Player == null) return false;
        float distance = Vector3.Distance(stateMachine.transform.position, stateMachine.Player.transform.position);
        return distance <= stateMachine.PlayerChasingRange;
    }

    protected bool IsInAttackRange()
    {
        if (stateMachine.Player == null) return false;
        float distance = Vector3.Distance(stateMachine.transform.position, stateMachine.Player.transform.position);
        return distance <= stateMachine.AttackRange;
    }

    protected void FacePlayer()
    {
        if (stateMachine.Player == null) return;

        Vector3 direction = stateMachine.Player.transform.position - stateMachine.transform.position;
        direction.y = 0f;

        if (direction != Vector3.zero)
        {
            stateMachine.transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    protected void Move(float deltaTime)
    {
        Move(Vector3.zero, deltaTime);
    }

    protected void Move(Vector3 motion, float deltaTime)
    {
        Vector3 movement = motion;

        if (stateMachine.ForceReceiver != null)
        {
            movement += stateMachine.ForceReceiver.Movement;
        }

        if (stateMachine.CharacterController != null && stateMachine.CharacterController.enabled)
        {
            stateMachine.CharacterController.Move(movement * deltaTime);
        }

        if (stateMachine.NavMeshAgent != null && stateMachine.NavMeshAgent.enabled && stateMachine.NavMeshAgent.isOnNavMesh)
        {
            stateMachine.NavMeshAgent.nextPosition = stateMachine.transform.position;
        }
    }
}