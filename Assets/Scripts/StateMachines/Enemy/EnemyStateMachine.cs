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

    public GameObject Player { get; private set; }

    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private void Start()
    {
        // --- Auto-assign components if not set in Inspector ---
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
            // Configure the NavMeshAgent
            NavMeshAgent.updatePosition = false;
            NavMeshAgent.updateRotation = false;
            NavMeshAgent.speed = MovementSpeed;
            NavMeshAgent.stoppingDistance = AttackRange;
        }

        // --- NEW: make sure the agent is actually on the NavMesh before any state runs ---
        TryPlaceOnNavMesh();

        // --- Start in idle state ---
        SwitchState(new EnemyIdleState(this));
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
        // --- NEW: keep Animator "Speed" synced with agent velocity for Blend Tree ---
        if (Animator == null || NavMeshAgent == null) return;

        float speed = 0f;

        if (NavMeshAgent.isActiveAndEnabled)
            speed = NavMeshAgent.desiredVelocity.magnitude;

        Animator.SetFloat(SpeedHash, speed);
    }

    // --- NEW: safely snap to NavMesh if not already on one ---
    private void TryPlaceOnNavMesh()
    {
        if (NavMeshAgent == null || !NavMeshAgent.isActiveAndEnabled) return;
        if (NavMeshAgent.isOnNavMesh) return;

        // Try to find nearby navmesh surface and warp onto it
        if (NavMesh.SamplePosition(transform.position, out var hit, 3f, NavMesh.AllAreas))
        {
            NavMeshAgent.Warp(hit.position);
        }
        else
        {
            Debug.LogWarning($"{name}: Could not find NavMesh nearby!");
        }
    }

    private void HandleTakeDamage()
    {
        // Placeholder for Hurt/Flinch logic
    }

    private void HandleDie()
    {
        Destroy(gameObject, 3f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, PlayerChasingRange);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }
}
