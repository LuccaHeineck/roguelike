/* 
 * ItemEffectApplier é uma classe estática responsável por aplicar e remover os efeitos de um item nos stats do jogador.
 * Ela tem métodos para aplicar ou remover um item inteiro ou uma pilha de itens: cada bônus de status (StatModifier) entra ou sai dos PlayerStats uma vez por cópia.
 * Além disso, ela interage com o PassiveEffectController para adicionar ou remover os efeitos passivos associados ao item.
 */

public static class ItemEffectApplier
{
    public static void ApplyItem(ItemData itemData, PlayerStats playerStats)
    {
        ApplyItemStack(itemData, playerStats, 1);
    }

    public static void ApplyItemStack(ItemData itemData, PlayerStats playerStats, int stackCount)
    {
        if (itemData == null || playerStats == null || stackCount <= 0)
        {
            return;
        }

        for (int stackIndex = 0; stackIndex < stackCount; stackIndex++)
        {
            foreach (StatModifier modifier in itemData.StatModifiers)
            {
                if (modifier == null)
                {
                    continue;
                }

                playerStats.AddBonus(modifier.Stat, modifier.Type, modifier.Value);
            }
        }

        PassiveEffectController passiveController = ResolveOrCreatePassiveController(playerStats);

        if (passiveController != null)
        {
            passiveController.AddItemEffects(itemData, stackCount);
        }
    }

    public static void RemoveItem(ItemData itemData, PlayerStats playerStats)
    {
        RemoveItemStack(itemData, playerStats, 1);
    }

    public static void RemoveItemStack(ItemData itemData, PlayerStats playerStats, int stackCount)
    {
        if (itemData == null || playerStats == null || stackCount <= 0)
        {
            return;
        }

        for (int stackIndex = 0; stackIndex < stackCount; stackIndex++)
        {
            foreach (StatModifier modifier in itemData.StatModifiers)
            {
                if (modifier == null)
                {
                    continue;
                }

                playerStats.RemoveBonus(modifier.Stat, modifier.Type, modifier.Value);
            }
        }

        PassiveEffectController passiveController = ResolveOrCreatePassiveController(playerStats);

        if (passiveController != null)
        {
            passiveController.RemoveItemEffects(itemData, stackCount);
        }
    }

    private static PassiveEffectController ResolveOrCreatePassiveController(PlayerStats playerStats)
    {
        if (playerStats == null)
            return null;

        PassiveEffectController controller = playerStats.GetComponent<PassiveEffectController>()
            ?? playerStats.GetComponentInParent<PassiveEffectController>()
            ?? playerStats.GetComponentInChildren<PassiveEffectController>();

        if (controller != null)
            return controller;

        return playerStats.transform.root.gameObject.AddComponent<PassiveEffectController>();
    }
}
