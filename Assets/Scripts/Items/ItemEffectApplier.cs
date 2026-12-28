/* 
 * ItemEffectApplier é uma classe estática responsável por aplicar e remover os efeitos de um item nos stats do jogador.
 * Ela tem métodos para aplicar ou remover um item inteiro ou uma pilha de itens: cada bônus de status (StatModifier) entra ou sai dos PlayerStats uma vez por cópia.
 * Depois dos status, ela adiciona ou remove os efeitos passivos do item no PassiveEffectController, com o item como source.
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

        foreach (PassiveEffect effect in itemData.PassiveEffects)
        {
            passiveController.Add(effect, itemData, stackCount);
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

        foreach (PassiveEffect effect in itemData.PassiveEffects)
        {
            passiveController.Remove(effect, itemData, stackCount);
        }
    }

    // O controller fica no mesmo objeto do PlayerStats
    private static PassiveEffectController ResolveOrCreatePassiveController(PlayerStats playerStats)
    {
        if (playerStats.TryGetComponent(out PassiveEffectController controller))
            return controller;

        return playerStats.gameObject.AddComponent<PassiveEffectController>();
    }
}
