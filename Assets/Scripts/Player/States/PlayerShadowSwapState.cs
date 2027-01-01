using UnityEngine;

// Avança como o dash e deixa uma sombra no lugar de onde saiu.
// Com a sombra viva, o próximo aperto troca o player de lugar com ela.
// A recarga só começa quando a sombra some ou é trocada
public class PlayerShadowSwapState : PlayerDashState
{
    private readonly ShadowClone shadowPrefab;
    private readonly float shadowLifetime;
    private readonly float swapDelay;
    private readonly ShadowMist mistPrefab;
    private readonly float mistRadius;
    private readonly float swapDamagePercent;
    private readonly float explosionDamagePercent;

    // Só existe uma sombra por vez
    private ShadowClone currentShadow;

    private bool isSwapping;
    private bool isDashing;
    private float dashEndedAt;

    // Sem sombra: pode avançar. Com sombra: só troca depois do avanço e do swapDelay
    public override bool CanUse => currentShadow == null
        || (!isDashing && Time.time >= dashEndedAt + swapDelay);

    public PlayerShadowSwapState(PlayerControl player, AbilitySlotType slot, float distance, float duration,
        ShadowClone shadowPrefab, float shadowLifetime, float swapDelay,
        ShadowMist mistPrefab, float mistRadius, float swapDamagePercent, float explosionDamagePercent,
        SoundData dashSound)
        : base(player, slot, distance, duration, dashSound)
    {
        this.shadowPrefab = shadowPrefab;
        this.shadowLifetime = shadowLifetime;
        this.swapDelay = swapDelay;
        this.mistPrefab = mistPrefab;
        this.mistRadius = mistRadius;
        this.swapDamagePercent = swapDamagePercent;
        this.explosionDamagePercent = explosionDamagePercent;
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

        // A névoa fere em volta de onde o player chega
        Burst(shadowPosition, swapDamagePercent, MistShape.Swap);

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

        currentShadow.Expired += HandleShadowExpired;
        currentShadow.Ended += HandleShadowEnded;
    }

    // A sombra acabou sozinha: explode onde está
    private void HandleShadowExpired()
    {
        Burst(currentShadow.transform.position, explosionDamagePercent, MistShape.Explosion);
    }

    private void HandleShadowEnded()
    {
        if (currentShadow != null)
        {
            currentShadow.Expired -= HandleShadowExpired;
            currentShadow.Ended -= HandleShadowEnded;
        }

        currentShadow = null;
        player.Abilities.StartCooldown(slot, this);
    }

    // Névoa e dano em área, na troca e na explosão
    private void Burst(Vector3 position, float damagePercent, MistShape shape)
    {
        if (mistPrefab != null)
            Object.Instantiate(mistPrefab).Show(position, mistRadius, shape);
        else
            Debug.LogWarning("[PlayerShadowSwapState] mistPrefab was not assigned.");

        DamageSource source = player.GetComponent<DamageSource>();
        if (source == null) return;

        int damage = Mathf.Max(1, Mathf.RoundToInt(source.Damage * damagePercent));

        // Pés pelo offset, e não pelos bounds: logo depois da troca, a física ainda está na posição antiga
        Vector2 groundPoint = position + player.transform.TransformVector(player.BodyCollider.offset);

        AreaDamage.Hit(source, position, groundPoint, mistRadius, damage, usesShadowSound: true);
    }

    private void DismissShadow()
    {
        if (currentShadow != null)
            currentShadow.Dismiss();
    }
}
