using UnityEngine;

[CreateAssetMenu(fileName = "Dash", menuName = "Game/Abilities/Dash")]
public class DashBehaviour : AbilityBehaviour
{
    [SerializeField] private float duration = 0.15f;
    [SerializeField] private float distance = 5f;

    public override PlayerAbilityState CreateState(PlayerControl player, AbilitySlotType slot) => new PlayerDashState(player, slot, distance, duration);
}