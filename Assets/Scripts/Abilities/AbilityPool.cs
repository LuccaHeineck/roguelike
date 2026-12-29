using System.Collections.Generic;
using UnityEngine;

// Habilidades que podem aparecer nas recompensas
[CreateAssetMenu(fileName = "AbilityPool", menuName = "Game/Abilities/Ability Pool")]
public class AbilityPool : ScriptableObject
{
    [SerializeField] private List<AbilityData> abilities = new();

    // Hoje todas têm a mesma chance. Se as habilidades ganharem raridade, o peso de cada uma entra neste sorteio
    public List<AbilityData> PickRandom(System.Predicate<AbilityData> canOffer, int count)
    {
        // FindAll devolve uma lista nova, então embaralhar não mexe no asset
        List<AbilityData> remaining = abilities.FindAll(a => a != null && a.behaviour != null && canOffer(a));
        Shuffle(remaining);

        List<AbilityData> result = new();

        // primeiro, uma de cada tecla
        foreach (AbilityData ability in remaining)
        {
            if (result.Count < count && !result.Exists(r => r.slot == ability.slot))
                result.Add(ability);
        }

        // se faltar, completa com as que sobraram
        foreach (AbilityData ability in remaining)
        {
            if (result.Count < count && !result.Contains(ability))
                result.Add(ability);
        }

        return result;
    }

    private static void Shuffle(List<AbilityData> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
