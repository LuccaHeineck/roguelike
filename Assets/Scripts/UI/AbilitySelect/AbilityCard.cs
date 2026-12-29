using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AbilityCard : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private Image iconImage;
    [SerializeField] private Button button;

    // replaced: a habilidade que sai do slot se esta for escolhida, ou null
    public void Setup(AbilityData ability, AbilityData replaced, Action<AbilityData> onSelected)
    {
        nameText.text = $"[{GetKeyName(ability.slot)}] {ability.abilityName}";

        descriptionText.text = replaced != null
            ? $"{ability.description}\nSubstitui: {replaced.abilityName}"
            : ability.description;

        iconImage.sprite = ability.icon;
        iconImage.enabled = ability.icon != null;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onSelected(ability));
    }

    private static string GetKeyName(AbilitySlotType slot) => slot switch
    {
        AbilitySlotType.Primary => "M1",
        AbilitySlotType.Secondary => "M2",
        AbilitySlotType.Movement => "Shift",
        AbilitySlotType.Special => "R",
        _ => "?"
    };
}
