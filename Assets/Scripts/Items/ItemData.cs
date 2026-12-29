using System.Collections.Generic;
using UnityEngine;

/* 
 * ItemData é uma classe que representa os dados de um item no jogo. Ela é um ScriptableObject que pode ser criado como um asset no Unity.
 * Cada item tem um ID, nome, descrição (lore), sprite, bônus de status (StatModifier) e efeitos passivos (PassiveEffect).
 * O texto do efeito não é escrito à mão: ItemEffectText monta a partir dos bônus e dos efeitos, então sempre bate com os valores.
 */

[CreateAssetMenu(fileName = "NewItem", menuName = "Game/Items/Definitions/Item Data")]
public class ItemData : ScriptableObject
{
    [SerializeField] private string itemId;
    [SerializeField] private string itemName;

    [Tooltip("Lore do item; aparece só no inventário")]
    [TextArea(2, 5)]
    [SerializeField] private string itemDescription;

    [SerializeField] private Sprite itemSprite;
    [SerializeField] private List<StatModifier> statModifiers = new List<StatModifier>();
    [SerializeField] private List<PassiveEffect> passiveEffects = new List<PassiveEffect>();

    [Tooltip("O player só pode ter um")]
    [SerializeField] private bool isUnique;

    public string ItemId => itemId;
    public string ItemName => itemName;
    public string ItemDescription => itemDescription;
    public Sprite ItemSprite => itemSprite;
    public IReadOnlyList<StatModifier> StatModifiers => statModifiers;
    public IReadOnlyList<PassiveEffect> PassiveEffects => passiveEffects;
    public bool IsUnique => isUnique;

    // Um texto por linha: primeiro os status, depois os efeitos passivos. Outra fonte de efeito entra aqui
    public string ItemEffectText
    {
        get
        {
            List<string> lines = new List<string>();

            foreach (StatModifier modifier in statModifiers)
            {
                if (modifier != null)
                    lines.Add(modifier.GetDescription());
            }

            foreach (PassiveEffect effect in passiveEffects)
            {
                if (effect != null && !string.IsNullOrEmpty(effect.Description))
                    lines.Add(effect.Description);
            }

            return string.Join("\n", lines);
        }
    }

    // Avisa no Console sobre erros comuns ao montar o item no Inspector
    private void OnValidate()
    {
        if (string.IsNullOrWhiteSpace(itemId))
            Debug.LogWarning($"[ItemData] '{name}' has an empty itemId.", this);

        if (string.IsNullOrWhiteSpace(itemName))
            Debug.LogWarning($"[ItemData] '{name}' has an empty itemName.", this);

        foreach (StatModifier modifier in statModifiers)
        {
            if (modifier == null || modifier.Type != StatModifierType.Percent)
                continue;

            if (modifier.Value > 5f || modifier.Value < -1f)
                Debug.LogWarning($"[ItemData] '{name}' has a Percent {modifier.Stat} of {modifier.Value}. Remember that 0.1 = 10%.", this);
        }

        for (int i = 0; i < passiveEffects.Count; i++)
        {
            if (passiveEffects[i] == null)
                Debug.LogWarning($"[ItemData] '{name}' has an empty slot in passiveEffects (element {i}).", this);
        }
    }
}
