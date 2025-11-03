using UnityEngine;

public class PlayerFallingState : PlayerBaseState
{
    private readonly int FallHash = Animator.StringToHash("Fall");
    
    private Vector3 momentum;
    
    public PlayerFallingState(PlayerStateMachine stateMachine) : base(stateMachine) { }
    
    public override void Enter()
    {
        momentum = stateMachine.Controller.velocity;
        momentum.y = 0f;
        
        stateMachine.Animator.CrossFadeInFixedTime(FallHash, 0.1f);
    }
    
    public override void Tick(float deltaTime)
    {
        Move(momentum, deltaTime);
        
        if (stateMachine.Controller.isGrounded)
        {
            ReturnToMovement();
            return;
        }
        
        FaceMovementDirection(momentum, deltaTime);
    }
    
    public override void Exit()
    {
        
    }
    
    private void ReturnToMovement()
    {
        stateMachine.SwitchState(new PlayerMovementState(stateMachine));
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
