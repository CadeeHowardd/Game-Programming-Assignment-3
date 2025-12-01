using UnityEngine;
using UnityEngine.AI;

public class EnemyStateMachine : StateMachine
{
    [field: SerializeField] public CharacterController CharacterController { get; private set; }
    [field: SerializeField] public Animator Animator { get; private set; }
    [field: SerializeField] public ForceReceiver ForceReceiver { get; private set; }
    [field: SerializeField] public Health Health { get; private set; }
    [field: SerializeField] public Target Target { get; private set; }
    [field: SerializeField] public NavMeshAgent NavMeshAgent { get; private set; }
    [field: SerializeField] public WeaponDamage Weapon { get; private set; }

    [field: SerializeField] public float MovementSpeed { get; private set; } = 3.5f;
    [field: SerializeField] public float PlayerChasingRange { get; private set; } = 10f;
    [field: SerializeField] public float AttackRange { get; private set; } = 2f;

    [field: SerializeField] public int AttackDamage { get; private set; } = 10;
    [field: SerializeField] public float AttackKnockback { get; private set; } = 5f;

    [field: SerializeField] public Transform[] PatrolPoints { get; private set; }
    public int CurrentPatrolIndex { get; set; } = -1;

    public GameObject Player { get; private set; }

    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private void Start()
    {
        CharacterController ??= GetComponent<CharacterController>();
        Animator ??= GetComponent<Animator>();
        NavMeshAgent ??= GetComponent<NavMeshAgent>();
        Health ??= GetComponent<Health>();
        ForceReceiver ??= GetComponent<ForceReceiver>();
        Target ??= GetComponent<Target>();

        Player = GameObject.FindGameObjectWithTag("Player");

        if (Animator != null) Animator.applyRootMotion = false;

        if (NavMeshAgent != null)
        {
            NavMeshAgent.updatePosition = false;
            NavMeshAgent.updateRotation = false;
            NavMeshAgent.speed = MovementSpeed;
            NavMeshAgent.stoppingDistance = AttackRange;
        }

        TryPlaceOnNavMesh();

        if (PatrolPoints != null && PatrolPoints.Length >= 2)
        {
            SwitchState(new EnemyPatrollingState(this));
        }
        else
        {
            SwitchState(new EnemyIdleState(this));
        }
    }

    private void OnEnable()
    {
        if (Health != null)
        {
            Health.OnTakeDamage += HandleTakeDamage;
            Health.OnDie += HandleDie;
        }
    }

    private void OnDisable()
    {
        if (Health != null)
        {
            Health.OnTakeDamage -= HandleTakeDamage;
            Health.OnDie -= HandleDie;
        }
    }

    private void LateUpdate()
    {
        if (Animator == null || NavMeshAgent == null) return;

        float speed = 0f;
        if (NavMeshAgent.isActiveAndEnabled)
            speed = NavMeshAgent.desiredVelocity.magnitude;

        Animator.SetFloat(SpeedHash, speed);
    }

    private void TryPlaceOnNavMesh()
    {
        if (NavMeshAgent == null || !NavMeshAgent.isActiveAndEnabled) return;
        if (NavMeshAgent.isOnNavMesh) return;

        if (NavMesh.SamplePosition(transform.position, out var hit, 3f, NavMesh.AllAreas))
        {
            NavMeshAgent.Warp(hit.position);
        }
    }

    private void HandleTakeDamage()
    {
        SwitchState(new EnemyImpactState(this));
    }

    private void HandleDie()
    {
        SwitchState(new EnemyDeathState(this));
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, PlayerChasingRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }
}