using UnityEngine;

[CreateAssetMenu(fileName = "Heal", menuName = "Game/Abilities/Heal")]
public class HealBehaviour : AbilityBehaviour
{
    [SerializeField, Min(1)] private int amount = 50;

    public override PlayerAbilityState CreateState(PlayerControl player, AbilitySlotType slot)
        => new PlayerHealState(player, slot, amount);
}
