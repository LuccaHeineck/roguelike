using UnityEngine;

// Lâmina de Sombra (M2) do Caligo: corte que voa na direção da mira e atravessa inimigos
[CreateAssetMenu(fileName = "ShadowBlade", menuName = "Game/Abilities/Shadow Blade")]
public class ShadowBladeBehaviour : AbilityBehaviour
{
    [Tooltip("Corte lançado pela habilidade")]
    [SerializeField] private ShadowBlade bladePrefab;
    [Tooltip("Dano de cada acerto, em fração do dano do player (1 = 100%)")]
    [SerializeField, Min(0f)] private float damagePercent = 1f;
    [Tooltip("Velocidade do corte, em unidades por segundo")]
    [SerializeField, Min(0.01f)] private float speed = 20f;
    [Tooltip("Distância máxima que o corte voa")]
    [SerializeField, Min(0f)] private float range = 10f;
    [Tooltip("Área que fere (X = espessura na direção do voo, Y = largura). Não muda o desenho")]
    [SerializeField, Min(0.01f)] private Vector2 size = new Vector2(0.5f, 1.5f);
    [Tooltip("Segundos até poder andar ou usar outra habilidade")]
    [SerializeField, Min(0f)] private float releaseTime = 0.25f;
    [Tooltip("Segundos da animação do lançamento, até voltar ao parado")]
    [SerializeField, Min(0f)] private float animationDuration = 0.54f;

    public override PlayerAbilityState CreateState(PlayerControl player, AbilitySlotType slot)
        => new PlayerShadowBladeState(player, slot, bladePrefab, damagePercent, speed, range, size,
            releaseTime, animationDuration);
}
