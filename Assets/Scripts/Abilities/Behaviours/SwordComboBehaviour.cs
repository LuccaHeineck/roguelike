using UnityEngine;

[CreateAssetMenu(fileName = "SwordCombo", menuName = "Game/Abilities/Sword Combo")]
public class SwordComboBehaviour : AbilityBehaviour
{
    [Tooltip("Avanço e tempos de cada golpe")]
    [SerializeField] private MeleeAttackData attackData;
    [SerializeField, Min(1)] private int comboHits = 2;

    public override PlayerAbilityState CreateState(PlayerControl player, AbilitySlotType slot) => new PlayerAttackState(player, slot, attackData, comboHits);
}