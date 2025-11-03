using UnityEngine;

public class PlayerJumpingState : PlayerBaseState
{
    private readonly int JumpHash = Animator.StringToHash("Jump");
    
    private Vector3 momentum;
    
    public PlayerJumpingState(PlayerStateMachine stateMachine) : base(stateMachine) { }
    
    public override void Enter()
    {
        stateMachine.ForceReceiver.Jump(stateMachine.JumpForce);
        
        momentum = stateMachine.Controller.velocity;
        momentum.y = 0f;
        
        stateMachine.Animator.CrossFadeInFixedTime(JumpHash, 0.1f);
    }
    
    public override void Tick(float deltaTime)
    {
        Move(momentum, deltaTime);
        
        if (stateMachine.Controller.velocity.y <= 0)
        {
            stateMachine.SwitchState(new PlayerFallingState(stateMachine));
            return;
        }
        
        FaceMovementDirection(momentum, deltaTime);
    }
    
    public override void Exit()
    {
        
    }
    
    private void FaceMovementDirection(Vector3 movement, float deltaTime)
    {
        if (movement != Vector3.zero)
        {
            stateMachine.transform.rotation = Quaternion.Lerp(
                stateMachine.transform.rotation,
                Quaternion.LookRotation(movement),
                deltaTime * stateMachine.RotationSpeed
            );
        }
    }
    
    private void Move(Vector3 motion, float deltaTime)
    {
        stateMachine.Controller.Move((motion + stateMachine.ForceReceiver.Movement) * deltaTime);
    }
}
