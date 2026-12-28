using UnityEngine;

// Conta do dano final contra a defesa; separada para os projéteis usarem a mesma
public static class DamageFormula
{
    // Cada 100 de defesa corta o dano pela metade, sem nunca zerar
    public static int Calculate(int damage, int defense)
    {
        int safeDefense = Mathf.Max(0, defense);
        float finalDamage = damage * 100f / (100f + safeDefense);

        return Mathf.Max(1, Mathf.RoundToInt(finalDamage));
    }
}
