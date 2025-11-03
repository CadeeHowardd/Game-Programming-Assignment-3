using UnityEngine;

public class PlayerMovementState : PlayerBaseState
{
    public PlayerMovementState(PlayerStateMachine stateMachine) : base(stateMachine) { }
    
    public override void Enter()
    {
        if (stateMachine.InputReader != null)
        {
            stateMachine.InputReader.JumpEvent += OnJump;
            stateMachine.InputReader.AttackEvent += OnAttack;
        }
        
        if (stateMachine.Animator != null)
        {
            stateMachine.Animator.CrossFadeInFixedTime("MovementBlendTree", 0.1f);
        }
    }
    
    public override void Tick(float deltaTime)
    {
        if (stateMachine.InputReader == null) return;
        
        Vector3 movement = CalculateMovement();
        
        Move(movement * stateMachine.MovementSpeed, deltaTime);
        
        // Update animator based on movement
        if (stateMachine.Animator != null)
        {
            if (stateMachine.InputReader.MovementValue == Vector2.zero)
            {
                stateMachine.Animator.SetFloat("MovementSpeed", 0, 0.1f, deltaTime);
                return;
            }
            
            stateMachine.Animator.SetFloat("MovementSpeed", 1, 0.1f, deltaTime);
        }
        
        FaceMovementDirection(movement, deltaTime);
    }
    
    public override void Exit()
    {
        if (stateMachine.InputReader != null)
        {
            stateMachine.InputReader.JumpEvent -= OnJump;
            stateMachine.InputReader.AttackEvent -= OnAttack;
        }
    }
    
    private Vector3 CalculateMovement()
    {
        if (stateMachine.MainCameraTransform == null)
            return Vector3.zero;
        
        Vector3 forward = stateMachine.MainCameraTransform.forward;
        Vector3 right = stateMachine.MainCameraTransform.right;
        
        forward.y = 0;
        right.y = 0;
        
        forward.Normalize();
        right.Normalize();
        
        return forward * stateMachine.InputReader.MovementValue.y + 
               right * stateMachine.InputReader.MovementValue.x;
    }
    
    private void OnJump()
    {
        if (stateMachine.Controller != null && stateMachine.Controller.isGrounded)
        {
            stateMachine.SwitchState(new PlayerJumpingState(stateMachine));
        }
    }
    
    private void OnAttack()
    {
        if (stateMachine.Attacks != null && stateMachine.Attacks.Length > 0)
        {
            stateMachine.SwitchState(new PlayerAttackingState(stateMachine, 0));
        }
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
        if (stateMachine.Controller == null) return;
        
        Vector3 combinedMovement = motion;
        if (stateMachine.ForceReceiver != null)
        {
            combinedMovement += stateMachine.ForceReceiver.Movement;
        }
        
        stateMachine.Controller.Move(combinedMovement * deltaTime);
    }
}