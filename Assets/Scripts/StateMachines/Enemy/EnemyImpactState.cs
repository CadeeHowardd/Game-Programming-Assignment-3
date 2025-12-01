using UnityEngine;

public class EnemyImpactState : EnemyBaseState
{
    readonly int ImpactHash = Animator.StringToHash("Impact");
    const float ImpactDuration = 1.0f;
    float timer;

    public EnemyImpactState(EnemyStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        timer = 0f;

        if (stateMachine.NavMeshAgent != null)
        {
            stateMachine.NavMeshAgent.isStopped = true;
        }

        stateMachine.Animator.CrossFadeInFixedTime(ImpactHash, 0.1f);
    }

    public override void Tick(float deltaTime)
    {
        timer += deltaTime;
        Move(deltaTime);

        if (timer >= ImpactDuration)
        {
            stateMachine.SwitchState(new EnemyChasingState(stateMachine));
        }
    }

    public override void Exit() { }
}