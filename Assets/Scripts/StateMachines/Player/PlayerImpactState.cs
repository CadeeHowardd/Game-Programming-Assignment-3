using UnityEngine;

public class PlayerImpactState : PlayerBaseState
{
    readonly int ImpactHash = Animator.StringToHash("Impact");
    const float ImpactDuration = 1.0f;
    float timer;

    public PlayerImpactState(PlayerStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        timer = 0f;
        stateMachine.Animator.CrossFadeInFixedTime(ImpactHash, 0.1f);
    }

    public override void Tick(float deltaTime)
    {
        timer += deltaTime;
        Move(Vector3.zero, deltaTime);

        if (timer >= ImpactDuration)
        {
            stateMachine.SwitchState(new PlayerMovementState(stateMachine));
        }
    }

    public override void Exit() { }
}