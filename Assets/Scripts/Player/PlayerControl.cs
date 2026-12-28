using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerControl : MonoBehaviour
{
    private const float moveInputDeadZoneSqr = 0.0001f;

    [SerializeField] private PlayerReference playerReference;
    [SerializeField] private PlayerCombatSettings combatSettings;
    [SerializeField] private MeleeAttackData attackData;

    [Header("Movement")]
    [SerializeField] private float dashDistance = 15f;
    [SerializeField] private float dashDuration = 0.15f;

    public float MovSpeed => Stats != null ? Stats.CurrentMoveSpeed : 0f;
    public float MovSpeedMultiplier { get; private set; }

    public float DashDistance => dashDistance;
    public float DashDuration => dashDuration;
    public MeleeAttackData AttackData => attackData;
    public Rigidbody2D Rb { get; private set; }
    // Os estados escolhem a velocidade aqui; quem aplica no corpo é o ApplyVelocity
    public Vector2 MoveVelocity { get; set; }
    public Collider2D BodyCollider { get; private set; }
    public Animator Animator { get; private set; }
    public SpriteRenderer SpriteRenderer { get; private set; }
    public Vector2 MoveInput { get; private set; }
    public Vector2 FacingDirection { get; private set; } = Vector2.down;
    // Os sprites só existem em 4 direções. Na diagonal exata, vale o lado
    public Vector2 FacingCardinal => Mathf.Abs(FacingDirection.x) >= Mathf.Abs(FacingDirection.y)
        ? new Vector2(Mathf.Sign(FacingDirection.x), 0f)
        : new Vector2(0f, Mathf.Sign(FacingDirection.y));
    public StateMachine StateMachine { get; private set; }
    public Health Health { get; private set; }
    public PlayerStats Stats { get; private set; }
    // Um clique feito um pouco antes da hora continua valendo por alguns instantes
    public bool AttackPressed => Time.time - attackPressedAt <= combatSettings.InputBuffer;
    public bool DashPressed { get; private set; }
    public float LastDashAt { get; private set; }
    public float DashCooldown { get; private set; } = 0.5f;

    public PlayerIdleState IdleState { get; private set; }
    public PlayerRunState RunState { get; private set; }
    public PlayerAttackState AttackState { get; private set; }
    public PlayerDashState DashState { get; private set; }

    public bool HasMoveInput => MoveInput.sqrMagnitude > moveInputDeadZoneSqr;
    public Vector2 MoveDirection => HasMoveInput ? MoveInput.normalized : Vector2.zero;

    public event Action OnTeleported;

    private bool attackRequested;
    private float attackPressedAt = float.NegativeInfinity;
    private Knockback knockback;

    void Awake()
    {
        Rb = GetComponent<Rigidbody2D>();
        BodyCollider = GetComponent<Collider2D>();
        Animator = GetComponent<Animator>();
        SpriteRenderer = GetComponent<SpriteRenderer>();
        Stats = GetComponent<PlayerStats>();
        Health = GetComponent<Health>();
        knockback = GetComponent<Knockback>();

        StateMachine = new StateMachine();

        IdleState = new PlayerIdleState(this);
        RunState = new PlayerRunState(this);
        AttackState = new PlayerAttackState(this);
        DashState = new PlayerDashState(this);
    }

    void OnEnable()
    {
        playerReference.Register(this);
    }

    void OnDisable()
    {
        playerReference.Unregister(this);
    }

    void Start()
    {
        Rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        StateMachine.ChangeState(IdleState);
    }

    void Update()
    {
        ResolveAttackRequest();
        UpdateAnimationSpeed();
        StateMachine.Update();
        ApplyVelocity();
    }

    // Enquanto o player é empurrado, o empurrão vale no lugar do movimento
    private void ApplyVelocity()
    {
        bool isPushed = knockback != null && knockback.Velocity != Vector2.zero;
        Rb.linearVelocity = isPushed ? knockback.Velocity : MoveVelocity;
    }

    // Muda o player de lugar na hora e avisa quem o segue, como a câmera
    public void Teleport(Vector3 position)
    {
        transform.position = position;
        OnTeleported?.Invoke();
    }

    public void Move(InputAction.CallbackContext context)
    {
        Vector2 input = context.ReadValue<Vector2>();

        MoveInput = input.sqrMagnitude > moveInputDeadZoneSqr ? input : Vector2.zero;
    }

    // Vira o player; sem direção, continua virado para onde estava
    public void Face(Vector2 direction)
    {
        if (direction != Vector2.zero)
            FacingDirection = direction.normalized;
    }

    public Vector2 GetAimDirection()
    {
        if (combatSettings.AimMode == AimMode.Mouse && Mouse.current != null)
        {
            // O mouse vem em pixels da tela; a câmera converte para posição no mundo
            Vector2 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            return mousePosition - (Vector2)transform.position;
        }

        return MoveDirection;
    }

    private void UpdateAnimationSpeed()
    {
        if (Stats != null && Stats.BaseMoveSpeed > 0.0f)
        {
            MovSpeedMultiplier = MovSpeed / Stats.BaseMoveSpeed;
            Animator.SetFloat("moveSpeedMultiplier", MovSpeedMultiplier);
        }
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (context.performed)
            attackRequested = true;
    }

    public void Dash(InputAction.CallbackContext context)
    {
        // O tempo de espera só começa a contar no fim do dash, então durante ele o botão não vale
        bool isDashing = StateMachine.CurrentState == DashState;

        if (context.performed && !isDashing && Time.time - LastDashAt > DashCooldown)
            DashPressed = true;
    }

    public void RegisterDashEnd() { LastDashAt = Time.time; }

    public void StartIdle()
    {
        StateMachine.ChangeState(IdleState);
    }

    public void StartRun()
    {
        StateMachine.ChangeState(RunState);
    }

    public void StartAttack()
    {
        ConsumeAttack();
        AttackState.ChooseStrike();
        StateMachine.ChangeState(AttackState);
    }

    public void StartDash()
    {
        ConsumeDash();
        StateMachine.ChangeState(DashState);
    }

    public void ConsumeAttack() => attackPressedAt = float.NegativeInfinity;

    public void ConsumeDash() => DashPressed = false;

    private void ResolveAttackRequest()
    {
        if (!attackRequested)
        {
            return;
        }

        attackRequested = false;

        if (IsPointerOverUI())
        {
            return;
        }

        attackPressedAt = Time.time;
    }

    private static bool IsPointerOverUI()
    {
        if (EventSystem.current == null)
        {
            return false;
        }

        return EventSystem.current.IsPointerOverGameObject();
    }
}
