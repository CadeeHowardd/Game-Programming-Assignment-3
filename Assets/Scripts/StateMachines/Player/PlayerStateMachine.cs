using UnityEngine;

public class PlayerStateMachine : StateMachine
{
    [Header("References")]
    public InputReader InputReader;
    public CharacterController Controller;
    public Animator Animator;
    public ForceReceiver ForceReceiver;
    public Health Health;
    public PlayerWealth Wealth;
    public WeaponHandler WeaponHandler;
    public Targeter Targeter;

    [Header("Movement Settings")]
    public float MovementSpeed = 5f;
    public float JumpForce = 5f;
    public float RotationSpeed = 10f;

    [Header("Combat")]
    public Attack[] Attacks;

    public Transform MainCameraTransform { get; private set; }

    private void Start()
    {
        MainCameraTransform = Camera.main.transform;
        SwitchState(new PlayerMovementState(this));
    }

    private void OnEnable()
    {
        if (Health != null)
        {
            Health.OnTakeDamage += HandleTakeDamage;
            Health.OnDie += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (Health != null)
        {
            Health.OnTakeDamage -= HandleTakeDamage;
            Health.OnDie -= HandleDeath;
        }
    }

    private void HandleTakeDamage()
    {
        SwitchState(new PlayerImpactState(this));
    }

    private void HandleDeath()
    {
        SwitchState(new PlayerDeathState(this));
    }
}

[System.Serializable]
public class Attack
{
    [field: SerializeField] public string AnimationName { get; private set; }
    [field: SerializeField] public float TransitionTime { get; private set; } = 0.15f;
    [field: SerializeField] public int ComboIndex { get; private set; } = -1;
    [field: SerializeField] public float ComboAttackTime { get; private set; } = 0.5f;
    [field: SerializeField] public int Damage { get; private set; } = 10;
    [field: SerializeField] public float Knockback { get; private set; } = 5f;
}