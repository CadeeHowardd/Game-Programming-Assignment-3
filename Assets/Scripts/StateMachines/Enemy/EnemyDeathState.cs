using UnityEngine;

public class EnemyDeathState : EnemyBaseState
{
    readonly int DeathHash = Animator.StringToHash("Death");
    const float DestroyTime = 5.0f;

    public EnemyDeathState(EnemyStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.Animator.CrossFadeInFixedTime(DeathHash, 0.1f);
        
        if (stateMachine.NavMeshAgent != null)
        {
            stateMachine.NavMeshAgent.enabled = false;
        }
        
        if (stateMachine.CharacterController != null)
        {
            stateMachine.CharacterController.enabled = false;
        }

        AudioController.Instance?.PlaySFX(0);
        
        GameObject.Destroy(stateMachine.gameObject, DestroyTime);
    }

    public override void Tick(float deltaTime) { }

    public override void Exit() { }
}