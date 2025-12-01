using UnityEngine;

public class PlayerDeathState : PlayerBaseState
{
    readonly int DeathHash = Animator.StringToHash("Death");

    public PlayerDeathState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        stateMachine.Animator.CrossFadeInFixedTime(DeathHash, 0.1f);
    }

    public override void Tick(float deltaTime) { }

    public override void Exit() { }
}