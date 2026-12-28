using System;
using System.Globalization;
using UnityEngine;

// Um bônus de status: qual stat, de que tipo e quanto. Serve para itens e, depois, deuses e raças
[Serializable]
public class StatModifier
{
    [SerializeField] private StatType stat;
    [SerializeField] private StatModifierType type;
    [Tooltip("Em Percent, 0.1 = 10%")]
    [SerializeField] private float value;

    public StatType Stat => stat;
    public StatModifierType Type => type;
    public float Value => value;

    // Texto mostrado no jogo, como "+20 de dano" ou "+10% de dano"
    public string GetDescription()
    {
        string statName = GetStatName(stat, out bool isFeminine);

        return type switch
        {
            StatModifierType.Flat => $"{FormatSigned(value)} de {statName}",
            StatModifierType.Percent => $"{FormatSigned(value * 100f)}% de {statName}",
            _ => $"{Capitalize(statName)} {(isFeminine ? "fixa" : "fixo")} em {FormatNumber(value)}"
        };
    }

    // O único lugar com o nome de cada stat no jogo
    public static string GetStatName(StatType stat, out bool isFeminine)
    {
        isFeminine = stat != StatType.Damage;

        return stat switch
        {
            StatType.MoveSpeed => "velocidade",
            StatType.MaxHealth => "vida máxima",
            StatType.Defense => "defesa",
            StatType.Damage => "dano",
            StatType.AttackSpeed => "velocidade de ataque",
            _ => stat.ToString()
        };
    }

    // Vírgula decimal e sem casas sobrando: 5, 2,5, 0,25
    public static string FormatNumber(float number)
    {
        return number.ToString("0.##", CultureInfo.InvariantCulture).Replace('.', ',');
    }

    private static string FormatSigned(float number)
    {
        return number < 0f ? $"-{FormatNumber(-number)}" : $"+{FormatNumber(number)}";
    }

    private static string Capitalize(string text)
    {
        return string.IsNullOrEmpty(text) ? text : char.ToUpper(text[0]) + text.Substring(1);
    }
}
