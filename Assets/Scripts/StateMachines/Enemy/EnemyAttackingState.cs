using UnityEngine;

public class EnemyAttackingState : EnemyBaseState
{
    readonly int AttackHash = Animator.StringToHash("Attack");
    const float AttackDuration = 1.5f;
    float timer;

    public EnemyAttackingState(EnemyStateMachine stateMachine) : base(stateMachine) { }

    public override void Enter()
    {
        timer = 0f;

        if (stateMachine.NavMeshAgent != null)
        {
            stateMachine.NavMeshAgent.isStopped = true;
        }

        FacePlayer();
        stateMachine.Animator.CrossFadeInFixedTime(AttackHash, 0.1f);

        if (stateMachine.Weapon != null)
        {
            stateMachine.Weapon.SetAttackData(stateMachine.AttackDamage, stateMachine.AttackKnockback);
        }
    }

    public override void Tick(float deltaTime)
    {
        timer += deltaTime;
        FacePlayer();

        if (timer >= AttackDuration)
        {
            stateMachine.SwitchState(new EnemyChasingState(stateMachine));
        }
    }

    public override void Exit() { }
}