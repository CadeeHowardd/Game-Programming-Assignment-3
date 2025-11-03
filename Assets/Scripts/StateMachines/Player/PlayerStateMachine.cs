using UnityEngine;

public class PlayerStateMachine : StateMachine
{
    [Header("References")]
    public InputReader InputReader;
    public CharacterController Controller;
    public Animator Animator;  // Changed from AnimatorComponent
    public ForceReceiver ForceReceiver;
    public Health Health;
    public PlayerWealth Wealth;
    public WeaponHandler WeaponHandler;
    public Targeter Targeter;

    [Header("Movement Settings")]
    public float MovementSpeed = 5f;  // Changed from MoveSpeed
    public float JumpForce = 5f;
    public float RotationSpeed = 10f;  // Added

    [Header("Combat")]
    public Attack[] Attacks;  // Added for attacking state

    // Properties that states expect
    public Transform MainCameraTransform { get; private set; }  // Changed from CameraTransform

    private void Start()
    {
        // Auto-assign the main camera if not manually set
        MainCameraTransform = Camera.main.transform;

        // Start in movement state
        SwitchState(new PlayerMovementState(this));
    }

    private void OnEnable()
    {

        if (Health != null)
        {
            Health.OnDie += HandleDeath;
        }
    }

    private void OnDisable()
    {
        if (Health != null)
        {
            Health.OnDie -= HandleDeath;
        }
    }

    private void HandleDeath()
    {
        // Player death handling - respawn or game over
        GameController gameController = FindObjectOfType<GameController>();
        if (gameController != null)
        {
            gameController.RespawnPlayer();
        }
    }
}

// Attack struct for combat system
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