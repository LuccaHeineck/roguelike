using System;
using System.Collections.Generic;

// Itens oferecidos ao player e quantas escolhas ainda restam (estátua, mercador...)
public class ItemOffer
{
    private readonly List<ItemData> items;
    private readonly int maxChoices;

    public event Action Changed;

    public IReadOnlyList<ItemData> Items => items;

    // 0 no limite = sem limite de escolhas
    public bool HasChoiceLimit => maxChoices > 0;
    public int RemainingChoices { get; private set; }

    public bool IsExhausted => items.Count == 0 || (HasChoiceLimit && RemainingChoices <= 0);

    public ItemOffer(IEnumerable<ItemData> offeredItems, int maxChoices)
    {
        items = new List<ItemData>(offeredItems);
        this.maxChoices = Math.Max(0, maxChoices);
        RemainingChoices = this.maxChoices;
    }

    // Tira os itens que o inventário não pode mais receber, como um único obtido em outro lugar
    public bool RemoveUnavailable(PlayerInventory inventory)
    {
        if (inventory == null)
            return false;

        int removed = items.RemoveAll(item => !inventory.CanReceive(item));
        if (removed == 0)
            return false;

        Changed?.Invoke();
        return true;
    }

    public bool Take(ItemData item)
    {
        if (IsExhausted || !items.Remove(item))
            return false;

        if (HasChoiceLimit)
            RemainingChoices--;

        Changed?.Invoke();
        return true;
    }
}
