using UnityEngine;

public class EnemyIdleState : EnemyBaseState
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    public EnemyIdleState(EnemyStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        var agent = stateMachine.NavMeshAgent;
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        if (stateMachine.Animator)
        {
            stateMachine.Animator.CrossFadeInFixedTime("Locomotion", 0.1f);
            stateMachine.Animator.SetFloat(SpeedHash, 0f);
        }
    }

    public override void Tick(float deltaTime)
    {
        Move(deltaTime);

        if (stateMachine.Animator)
            stateMachine.Animator.SetFloat(SpeedHash, 0f);

        if (IsInChaseRange())
        {
            stateMachine.SwitchState(new EnemyChasingState(stateMachine));
            return;
        }
    }

    public override void Exit() { }
}