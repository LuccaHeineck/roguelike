using System.Collections.Generic;
using UnityEngine;

/* 
 * PassiveEffectController é um componente que gerencia os efeitos passivos dos itens adquiridos pelo jogador.
 * Ele mantém uma lista de efeitos ativos e suas instâncias, e é responsável por aplicar, remover e atualizar esses efeitos durante o jogo.
 * O controlador também pode notificar os efeitos ativos quando o jogador causa um hit, permitindo que eles reajam a esse evento.
 */

public class PassiveEffectController : MonoBehaviour
{
    private class ActiveEntry
    {
        public ItemData ItemData;
        public List<PassiveEffectInstance> Instances;
    }

    private readonly List<ActiveEntry> activeEntries = new List<ActiveEntry>();
    private readonly List<PassiveEffectInstance> activeInstances = new List<PassiveEffectInstance>();

    private PassiveEffectContext context;

    private void Awake()
    {
        context = new PassiveEffectContext(gameObject);
    }

    private void Update()
    {
        for (int i = 0; i < activeInstances.Count; i++)
        {
            activeInstances[i].OnTick(context, Time.deltaTime);
        }
    }

    public void AddItemEffects(ItemData itemData)
    {
        AddItemEffects(itemData, 1);
    }

    public void AddItemEffects(ItemData itemData, int stackCount)
    {
        if (itemData == null || itemData.PassiveEffects == null || stackCount <= 0)
        {
            return;
        }

        for (int stackIndex = 0; stackIndex < stackCount; stackIndex++)
        {
            AddSingleItemEffects(itemData);
        }
    }

    private void AddSingleItemEffects(ItemData itemData)
    {
        if (itemData == null || itemData.PassiveEffects == null)
        {
            return;
        }

        List<PassiveEffectInstance> createdInstances = new List<PassiveEffectInstance>();

        for (int i = 0; i < itemData.PassiveEffects.Count; i++)
        {
            PassiveEffect passiveEffect = itemData.PassiveEffects[i];
            if (passiveEffect == null)
            {
                continue;
            }

            PassiveEffectInstance instance = passiveEffect.CreateInstance();
            if (instance == null)
            {
                continue;
            }
            instance.OnApply(context);
            createdInstances.Add(instance);
            activeInstances.Add(instance);
        }

        if (createdInstances.Count > 0)
        {
            activeEntries.Add(new ActiveEntry
            {
                ItemData = itemData,
                Instances = createdInstances
            });
        }
    }

    public void RemoveItemEffects(ItemData itemData)
    {
        RemoveItemEffects(itemData, 1);
    }

    public void RemoveItemEffects(ItemData itemData, int stackCount)
    {
        if (itemData == null || stackCount <= 0)
        {
            return;
        }

        for (int stackIndex = 0; stackIndex < stackCount; stackIndex++)
        {
            bool removed = RemoveSingleItemEffects(itemData);
            if (!removed)
            {
                return;
            }
        }
    }

    private bool RemoveSingleItemEffects(ItemData itemData)
    {
        if (itemData == null)
        {
            return false;
        }

        for (int entryIndex = 0; entryIndex < activeEntries.Count; entryIndex++)
        {
            ActiveEntry entry = activeEntries[entryIndex];
            if (entry.ItemData != itemData)
            {
                continue;
            }

            for (int i = 0; i < entry.Instances.Count; i++)
            {
                PassiveEffectInstance instance = entry.Instances[i];
                instance.OnRemove(context);
                activeInstances.Remove(instance);
            }

            activeEntries.RemoveAt(entryIndex);
            return true;
        }

        return false;
    }

    public int GetPassiveStackCount(ItemData itemData)
    {
        if (itemData == null)
        {
            return 0;
        }

        int count = 0;
        for (int i = 0; i < activeEntries.Count; i++)
        {
            if (activeEntries[i].ItemData == itemData)
            {
                count++;
            }
        }

        return count;
    }

    public void NotifyHitDealt(HitEventData hitData)
    {

        for (int i = 0; i < activeInstances.Count; i++)
        {
            activeInstances[i].OnHitDealt(context, hitData);
        }
    }
}
