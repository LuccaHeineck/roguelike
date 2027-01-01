using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class PlayerControl : MonoBehaviour
{
    private const float moveInputDeadZoneSqr = 0.0001f;

    [SerializeField] private PlayerReference playerReference;
    [SerializeField] private PlayerCombatSettings combatSettings;

    public float MovSpeed => Stats != null ? Stats.CurrentMoveSpeed : 0f;
    public float MovSpeedMultiplier { get; private set; }

    public Rigidbody2D Rb { get; private set; }
    // Os estados escolhem a velocidade aqui; quem aplica no corpo é o ApplyVelocity
    public Vector2 MoveVelocity { get; set; }
    public Collider2D BodyCollider { get; private set; }
    public Animator Animator { get; private set; }
    public SpriteRenderer SpriteRenderer { get; private set; }
    public Vector2 MoveInput { get; private set; }
    public Vector2 FacingDirection { get; private set; } = Vector2.down;
    public Vector2 FacingCardinal => ToCardinal(FacingDirection);
    public StateMachine StateMachine { get; private set; }
    public Health Health { get; private set; }
    public PlayerStats Stats { get; private set; }
    // Um aperto feito um pouco antes da hora continua valendo por alguns instantes
    public float InputBuffer => combatSettings.InputBuffer;

    public PlayerIdleState IdleState { get; private set; }
    public PlayerRunState RunState { get; private set; }

    public PlayerAbilities Abilities { get; private set; }

    public bool HasMoveInput => MoveInput.sqrMagnitude > moveInputDeadZoneSqr;
    public Vector2 MoveDirection => HasMoveInput ? MoveInput.normalized : Vector2.zero;

    public event Action OnTeleported;
    // Quando o último golpe de um combo sai, acertando alguém ou não
    public event Action<StrikeInfo> OnComboFinished;
    // Quando qualquer golpe de um combo sai, antes do OnComboFinished
    public event Action<StrikeInfo> OnComboStrike;

    // Ligado pelos ecos da Todos que já Fui enquanto eles estão ativos
    public bool HasActiveEchoes { get; set; }

    private bool attackRequested;
    private bool secondaryAttackRequested;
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
        Abilities = GetComponent<PlayerAbilities>();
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
        ResolveClickRequests();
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
        SetPosition(position);
        OnTeleported?.Invoke();
    }

    // Só muda a posição, mantendo o Z: a câmera desliza até lá em vez de pular
    public void SetPosition(Vector3 position)
    {
        transform.position = new Vector3(position.x, position.y, transform.position.z);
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

    // Desenho do golpe na direção da mira, usado pela espada e pela Lâmina de Sombra
    public void PlayStrikeAnimation(int comboStep)
    {
        Animator.SetFloat("lastInputX", FacingCardinal.x);
        Animator.SetFloat("lastInputY", FacingCardinal.y);

        SpriteRenderer.flipX = GetStrikeFlipX(FacingDirection, FacingCardinal);

        Animator.SetInteger("ComboStep", comboStep);
        Animator.SetTrigger("Attacking");
    }

    // Os sprites só existem em 4 direções. Na diagonal exata, vale o lado
    public static Vector2 ToCardinal(Vector2 direction)
    {
        return Mathf.Abs(direction.x) >= Mathf.Abs(direction.y)
            ? new Vector2(Mathf.Sign(direction.x), 0f)
            : new Vector2(0f, Mathf.Sign(direction.y));
    }

    // Golpes para cima e para baixo espelham conforme o lado da mira.
    // O desenho original de cima serve para a esquerda; o de baixo, para a direita.
    // O de lado só existe para a direita
    public static bool GetStrikeFlipX(Vector2 direction, Vector2 cardinal)
    {
        bool flipUp = cardinal.y > 0f && direction.x > 0f;
        bool flipDown = cardinal.y < 0f && direction.x < 0f;
        bool flipSide = cardinal.x < 0f;
        return flipUp || flipDown || flipSide;
    }

    public void NotifyComboFinished(StrikeInfo strike)
    {
        OnComboFinished?.Invoke(strike);
    }

    public void NotifyComboStrike(StrikeInfo strike)
    {
        OnComboStrike?.Invoke(strike);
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

    public void SecondaryAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
            secondaryAttackRequested = true;
    }

    public void Dash(InputAction.CallbackContext context)
    {
        if (context.performed)
            Abilities.Press(AbilitySlotType.Movement);
    }

    public void Special(InputAction.CallbackContext context)
    {
        if (context.performed)
            Abilities.Press(AbilitySlotType.Special);
    }

    public void StartIdle()
    {
        StateMachine.ChangeState(IdleState);
    }

    public void StartRun()
    {
        StateMachine.ChangeState(RunState);
    }

    // Os cliques esperam o Update para saber se foram em cima da UI
    private void ResolveClickRequests()
    {
        if (!attackRequested && !secondaryAttackRequested) return;

        if (!IsPointerOverUI())
        {
            if (attackRequested) Abilities.Press(AbilitySlotType.Primary);
            if (secondaryAttackRequested) Abilities.Press(AbilitySlotType.Secondary);
        }

        attackRequested = false;
        secondaryAttackRequested = false;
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
