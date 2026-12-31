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

    [Header("Mist")]
    [Tooltip("Névoa mostrada na área do dano, na troca e na explosão")]
    [SerializeField] private ShadowMist mistPrefab;
    [Tooltip("Raio da área de dano")]
    [SerializeField, Min(0f)] private float mistRadius = 2.5f;
    [Tooltip("Dano na chegada da troca, em fração do dano do player (1 = 100%)")]
    [SerializeField, Min(0f)] private float swapDamagePercent = 0.5f;
    [Tooltip("Dano quando a sombra acaba sozinha, em fração do dano do player (0.5 = 50%)")]
    [SerializeField, Min(0f)] private float explosionDamagePercent = 1f;

    [Header("Sound")]
    [Tooltip("Opcional: som do avanço. Na troca de lugar não toca")]
    [SerializeField] private SoundData dashSound;

    public override PlayerAbilityState CreateState(PlayerControl player, AbilitySlotType slot)
        => new PlayerShadowSwapState(player, slot, distance, duration, shadowPrefab, shadowLifetime, swapDelay,
            mistPrefab, mistRadius, swapDamagePercent, explosionDamagePercent, dashSound);
}
