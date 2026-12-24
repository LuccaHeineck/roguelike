using System.Collections.Generic;
using UnityEngine;

// Lista de itens que podem ser sorteados. É um arquivo do projeto, então todas as cenas usam a mesma.
[CreateAssetMenu(fileName = "ItemPool", menuName = "Game/Items/Item Pool")]
public class ItemPool : ScriptableObject
{
    [SerializeField] private List<ItemData> items = new List<ItemData>();

    public int Count => items.Count;

    public List<ItemData> PickRandom(int count)
    {
        // copia a lista para não modificar a original
        List<ItemData> remaining = new List<ItemData>(items);
        List<ItemData> result = new List<ItemData>();

        while (result.Count < count && remaining.Count > 0)
        {
            int index = Random.Range(0, remaining.Count);
            result.Add(remaining[index]);
            remaining.RemoveAt(index); // evita repetir o mesmo item
        }

        return result;
    }
}