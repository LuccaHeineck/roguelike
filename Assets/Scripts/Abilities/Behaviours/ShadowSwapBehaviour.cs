using UnityEngine;

// Troca das Sombras (Shift) do Caligo: avança e deixa a sombra; com ela viva, troca de lugar
[CreateAssetMenu(fileName = "ShadowSwap", menuName = "Game/Abilities/Shadow Swap")]
public class ShadowSwapBehaviour : AbilityBehaviour
{
    [SerializeField, Min(0.01f)] private float duration = 0.15f;
    [SerializeField, Min(0f)] private float distance = 5f;
    [SerializeField] private ShadowClone shadowPrefab;
    [Tooltip("Segundos que a sombra fica parada antes de sumir")]
    [SerializeField, Min(0f)] private float shadowLifetime = 3f;
    [Tooltip("Segundos depois do avanço até poder trocar")]
    [SerializeField, Min(0f)] private float swapDelay = 0.2f;

    public override PlayerAbilityState CreateState(PlayerControl player, AbilitySlotType slot)
        => new PlayerShadowSwapState(player, slot, distance, duration, shadowPrefab, shadowLifetime, swapDelay);
}
