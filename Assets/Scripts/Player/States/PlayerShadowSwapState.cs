using UnityEngine;

// Avança como o dash e deixa uma sombra no lugar de onde saiu
public class PlayerShadowSwapState : PlayerDashState
{
    private readonly ShadowClone shadowPrefab;
    private readonly float shadowLifetime;

    // Só existe uma sombra por vez
    private ShadowClone currentShadow;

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

    private void SpawnShadow()
    {
        if (currentShadow != null)
            Object.Destroy(currentShadow.gameObject);

        if (shadowPrefab == null)
        {
            Debug.LogWarning("[PlayerShadowSwapState] shadowPrefab was not assigned.");
            return;
        }

        currentShadow = Object.Instantiate(shadowPrefab);
        currentShadow.Show(player, player.FacingCardinal, shadowLifetime);
    }
}
