using UnityEngine;

public abstract class EnemyBaseState : State
{
    protected readonly EnemyStateMachine stateMachine;

    protected EnemyBaseState(EnemyStateMachine stateMachine)
    {
        this.stateMachine = stateMachine;
    }

    // Convenience: move with only forces (no desired motion)
    protected void Move(float deltaTime)
    {
        Move(Vector3.zero, deltaTime);
    }

    // Core move: desired motion + external forces (e.g., knockback)
    protected void Move(Vector3 motion, float deltaTime)
    {
        if (stateMachine == null) return;

        // Add force receiver movement if present
        Vector3 totalMotion = motion;
        if (stateMachine.ForceReceiver != null)
        {
            totalMotion += stateMachine.ForceReceiver.Movement;
        }

        // Prefer CharacterController if available
        if (stateMachine.CharacterController != null)
        {
            stateMachine.CharacterController.Move(totalMotion * deltaTime);
        }
        else
        {
            // Fallback: direct transform move
            stateMachine.transform.position += totalMotion * deltaTime;
        }

        // Keep agent synced to the transform if present
        if (stateMachine.NavMeshAgent != null)
        {
            stateMachine.NavMeshAgent.nextPosition = stateMachine.transform.position;
        }
    }

    // Face the player instantly (kept simple & traceable)
    protected void FacePlayer()
    {
        if (stateMachine == null || stateMachine.Player == null) return;

        Vector3 toPlayer = stateMachine.Player.transform.position - stateMachine.transform.position;
        toPlayer.y = 0f;

        if (toPlayer.sqrMagnitude > 0.0001f)
        {
            stateMachine.transform.rotation = Quaternion.LookRotation(toPlayer);
        }
    }

    // Utility: is player within chase range
    protected bool IsInChaseRange()
    {
        if (stateMachine == null || stateMachine.Player == null) return false;

        Vector3 a = stateMachine.transform.position;
        Vector3 b = stateMachine.Player.transform.position;

        // Using sqrMagnitude avoids an unnecessary sqrt but stays readable
        float sqrDist = (a - b).sqrMagnitude;
        float sqrRange = stateMachine.PlayerChasingRange * stateMachine.PlayerChasingRange;

        return sqrDist <= sqrRange;
    }
}
