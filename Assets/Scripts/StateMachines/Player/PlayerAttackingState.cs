using UnityEngine;

public class PlayerAttackingState : PlayerBaseState
{
    private Attack attack;
    private float attackDuration;
    private float attackTime;
    
    public PlayerAttackingState(PlayerStateMachine stateMachine, int attackIndex) : base(stateMachine)
    {
        attack = stateMachine.Attacks[attackIndex];
    }
    
    public override void Enter()
    {
        // Set weapon damage for this attack
        stateMachine.WeaponHandler.SetAttackData(attack.Damage, attack.Knockback);
        stateMachine.Animator.CrossFadeInFixedTime(attack.AnimationName, attack.TransitionTime);
        
        // Get the animation clip length
        AnimatorClipInfo[] clipInfo = stateMachine.Animator.GetCurrentAnimatorClipInfo(0);
        if (clipInfo.Length > 0)
        {
            attackDuration = clipInfo[0].clip.length;
        }
        else
        {
            attackDuration = 1f; // Default fallback
        }
        
        attackTime = 0f;
    }
    
    public override void Tick(float deltaTime)
    {
        attackTime += deltaTime;
        
        // Check if attack is finished
        if (attackTime >= attackDuration)
        {
            stateMachine.SwitchState(new PlayerMovementState(stateMachine));
        }
    }
    
    public override void Exit()
    {
        
    }
}