using UnityEngine;

[CreateAssetMenu(fileName = "SwordCombo", menuName = "Game/Abilities/Sword Combo")]
public class SwordComboBehaviour : AbilityBehaviour
{
    [SerializeField] private float hitDuration = 0.54f;
    [SerializeField] private int comboHits = 2;

    public override PlayerAbilityState CreateState(PlayerControl player, AbilitySlotType slot) => new PlayerAttackState(player, slot, hitDuration, comboHits);
}