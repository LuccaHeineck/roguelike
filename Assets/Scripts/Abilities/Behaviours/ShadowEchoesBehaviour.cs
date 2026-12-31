using UnityEngine;

// Todos que já Fui (R) do Caligo: por um tempo, cada golpe do combo chama ecos em volta do alvo
[CreateAssetMenu(fileName = "ShadowEchoes", menuName = "Game/Abilities/Shadow Echoes")]
public class ShadowEchoesBehaviour : AbilityBehaviour
{
    [SerializeField] private ShadowEchoSettings settings = new ShadowEchoSettings();

    public override PlayerAbilityState CreateState(PlayerControl player, AbilitySlotType slot)
        => new PlayerShadowEchoesState(player, slot, settings);
}
