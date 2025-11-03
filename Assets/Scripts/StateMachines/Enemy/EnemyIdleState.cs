using UnityEngine;

public class EnemyIdleState : EnemyBaseState
{
    private static readonly int SpeedHash      = Animator.StringToHash("Speed");
    private static readonly int LocomotionHash = Animator.StringToHash("Locomotion");

    public EnemyIdleState(EnemyStateMachine stateMachine) : base(stateMachine) { }

   public override void Enter()
    {
        // Stop pathing and stand still ONLY if the agent is on a NavMesh
        var agent = stateMachine.NavMeshAgent;
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        if (stateMachine.Animator)
        {
            // Use Locomotion or your Idle state name (must exist in Animator)
            stateMachine.Animator.CrossFadeInFixedTime(Animator.StringToHash("Locomotion"), 0.1f);
            stateMachine.Animator.SetFloat(Animator.StringToHash("Speed"), 0f);
        }
    }


    public override void Tick(float deltaTime)
    {
        // If your base class Move() applies external forces, keep it
        Move(deltaTime);

        if (stateMachine.Animator)
            stateMachine.Animator.SetFloat(SpeedHash, 0f); // stay idle in the tree

        if (IsInChaseRange())
        {
            stateMachine.SwitchState(new EnemyChasingState(stateMachine));
            return;
        }
    }

    public override void Exit() { }
}
