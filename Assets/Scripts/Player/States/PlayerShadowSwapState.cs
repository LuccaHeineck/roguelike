using UnityEngine;

// Avança como o dash e deixa uma sombra no lugar de onde saiu.
// Com a sombra viva, o próximo aperto troca o player de lugar com ela.
// A recarga só começa quando a sombra some ou é trocada
public class PlayerShadowSwapState : PlayerDashState
{
    private readonly ShadowClone shadowPrefab;
    private readonly float shadowLifetime;
    private readonly float swapDelay;

    // Só existe uma sombra por vez
    private ShadowClone currentShadow;

    private bool isSwapping;
    private bool isDashing;
    private float dashEndedAt;

    // Sem sombra: pode avançar. Com sombra: só troca depois do avanço e do swapDelay
    public override bool CanUse => currentShadow == null
        || (!isDashing && Time.time >= dashEndedAt + swapDelay);

    public PlayerShadowSwapState(PlayerControl player, AbilitySlotType slot, float distance, float duration,
        ShadowClone shadowPrefab, float shadowLifetime, float swapDelay) : base(player, slot, distance, duration)
    {
        this.shadowPrefab = shadowPrefab;
        this.shadowLifetime = shadowLifetime;
        this.swapDelay = swapDelay;
    }

    public override void Enter()
    {
        isSwapping = currentShadow != null;

        if (isSwapping)
        {
            Swap();
            return;
        }

        // Antes do base.Enter, que vira o player para a direção do movimento
        SpawnShadow();
        isDashing = true;
        base.Enter();
    }

    public override void Update()
    {
        if (!isSwapping)
        {
            base.Update();
            return;
        }

        // A troca é instantânea: volta na hora
        if (player.HasMoveInput)
            player.StartRun();
        else
            player.StartIdle();
    }

    public override void Exit()
    {
        if (isSwapping) return;

        base.Exit();
        isDashing = false;
        dashEndedAt = Time.time;
    }

    public override void OnReplaced()
    {
        DismissShadow();
    }

    // Sem sombra (prefab vazio ou ela já acabou): recarga normal. Senão, espera o Ended
    protected override void OnDashEnded()
    {
        if (currentShadow == null)
            base.OnDashEnded();
    }

    // Sem invencibilidade: IsDodging e excludeLayers não mudam
    private void Swap()
    {
        // Guarda antes do SwapTo: o Ended solta a referência da sombra
        Vector3 shadowPosition = currentShadow.transform.position;

        currentShadow.SwapTo(player.transform.position, player.FacingCardinal);
        player.SetPosition(shadowPosition);
        player.MoveVelocity = Vector2.zero;

        // Se a troca cancelou um golpe, o Animator ficaria no ataque até o fim
        player.Animator.ResetTrigger("Attacking");
        player.Animator.Play("Idle Blend Tree");
    }

    private void SpawnShadow()
    {
        if (shadowPrefab == null)
        {
            Debug.LogWarning("[PlayerShadowSwapState] shadowPrefab was not assigned.");
            return;
        }

        currentShadow = Object.Instantiate(shadowPrefab);
        currentShadow.Show(player, player.FacingCardinal, shadowLifetime);

        // Aqui, e não no construtor: ele roda num Awake, e o Health pode ainda não existir
        currentShadow.Ended += HandleShadowEnded;
        player.Health.OnDeath += DismissShadow;
    }

    private void HandleShadowEnded()
    {
        if (currentShadow != null)
            currentShadow.Ended -= HandleShadowEnded;

        currentShadow = null;
        player.Health.OnDeath -= DismissShadow;
        player.Abilities.StartCooldown(slot, this);
    }

    private void DismissShadow()
    {
        if (currentShadow != null)
            currentShadow.Dismiss();
    }
}
