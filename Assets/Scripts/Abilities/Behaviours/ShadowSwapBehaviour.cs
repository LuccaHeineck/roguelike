using UnityEngine;

// Troca das Sombras (Shift) do Caligo: por enquanto, avança e deixa a sombra
[CreateAssetMenu(fileName = "ShadowSwap", menuName = "Game/Abilities/Shadow Swap")]
public class ShadowSwapBehaviour : AbilityBehaviour
{
    [SerializeField, Min(0.01f)] private float duration = 0.15f;
    [SerializeField, Min(0f)] private float distance = 5f;
    [SerializeField] private ShadowClone shadowPrefab;
    [Tooltip("Segundos que a sombra fica parada antes de sumir")]
    [SerializeField, Min(0f)] private float shadowLifetime = 3f;

    public override PlayerAbilityState CreateState(PlayerControl player, AbilitySlotType slot)
        => new PlayerShadowSwapState(player, slot, distance, duration, shadowPrefab, shadowLifetime);
}
