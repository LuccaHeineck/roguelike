using UnityEngine;

// Avança como o dash e deixa uma sombra no lugar de onde saiu.
// A recarga só começa quando a sombra some
public class PlayerShadowSwapState : PlayerDashState
{
    private readonly ShadowClone shadowPrefab;
    private readonly float shadowLifetime;

    // Só existe uma sombra por vez
    private ShadowClone currentShadow;

    // Bloqueado enquanto a sombra existir
    public override bool CanUse => currentShadow == null;

    public PlayerShadowSwapState(PlayerControl player, AbilitySlotType slot, float distance, float duration,
        ShadowClone shadowPrefab, float shadowLifetime) : base(player, slot, distance, duration)
    {
        this.shadowPrefab = shadowPrefab;
        this.shadowLifetime = shadowLifetime;
    }

    public override void Enter()
    {
        // Antes do base.Enter, que vira o player para a direção do movimento
        SpawnShadow();
        base.Enter();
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
