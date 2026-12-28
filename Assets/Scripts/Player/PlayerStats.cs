using System.Collections.Generic;
using UnityEngine;
using System;

/*
 * PlayerStats:
 * Responsável por armazenar modificadores (flat, percent, override)
 * e calcular o valor final de um stat com base em um valor base.
 *
 * Valor = (base + soma dos fixos) × (1 + p) de cada porcentagem.
 * Com Override, vale o último adicionado.
 *
 * Stat novo: entrada no fim do enum StatType, campo base aqui e uma linha em GetBaseValue.
 * Só mexa em ClampStat se o stat precisar de arredondamento ou mínimo diferente de 0.
 */

public class PlayerStats : MonoBehaviour, IMaxHealthProvider, ICurrentHealthState, IDamageProvider, IDefenseProvider
{
    [Header("Base Stats")]
    [SerializeField] private float baseMoveSpeed = 10f;
    [SerializeField] private int baseMaxHealth = 10;
    [SerializeField] private int baseDamage = 1;
    [SerializeField] private int baseDefense = 0;
    [SerializeField] private float baseAttackSpeed = 1f;

    [Header("DEBUG (Read Only)")]
    [SerializeField] private int debugCurrentHealth;
    [SerializeField] private float debugMoveSpeed;
    [SerializeField] private int debugMaxHealth;
    [SerializeField] private int debugDefense;
    [SerializeField] private int debugDamage;
    [SerializeField] private float debugAttackSpeed;

    // Cada bônus fica guardado, e não só a soma, para remover sempre voltar ao valor original
    private readonly Dictionary<StatType, List<float>> flatBonuses = new();
    private readonly Dictionary<StatType, List<float>> percentBonuses = new();
    private readonly Dictionary<StatType, List<float>> overrideValues = new();

    private Health healthComponent;

    public float BaseMoveSpeed => baseMoveSpeed;
    public int BaseMaxHealth => baseMaxHealth;
    public int BaseDamage => baseDamage;
    public int BaseDefense => baseDefense;
    public float BaseAttackSpeed => baseAttackSpeed;

    // Calculados na hora, a partir dos bônus guardados
    public int CurrentMaxHealth => Mathf.RoundToInt(CalculateStat(StatType.MaxHealth));
    public int CurrentDefense => Mathf.RoundToInt(CalculateStat(StatType.Defense));
    public float CurrentMoveSpeed => CalculateStat(StatType.MoveSpeed);
    public int CurrentDamage => Mathf.RoundToInt(CalculateStat(StatType.Damage));
    public float CurrentAttackSpeed => CalculateStat(StatType.AttackSpeed);
    public int CurrentHeal { get; private set; }
    public int CurrentHealth { get; private set; }

    int ICurrentHealthState.CurrentHealth
    {
        get => CurrentHealth;
        set => CurrentHealth = value;
    }

    // Events for stat changes
    public event Action<StatType, float> OnStatChanged;  // (stat, newValue)
    public event Action<int, int> OnHealthChanged;  // (currentHealth, maxHealth)

    private void Awake()
    {
        // temporario para testes - remover apenas ao implementar atualizacao deste stat
        CurrentHeal = 0;

        healthComponent = GetComponent<Health>();

        if (healthComponent != null)
            healthComponent.OnHealthChanged += HandleHealthChanged;

        refreshCurrentStats();
    }

    private void OnDestroy()
    {
        if (healthComponent != null)
            healthComponent.OnHealthChanged -= HandleHealthChanged;
    }

    private void HandleHealthChanged(int currentHealth, int maxHealth)
    {
        debugCurrentHealth = currentHealth;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void AddBonus(StatType stat, StatModifierType type, float value)
    {
        GetBonusList(type, stat).Add(value);
        RecalculateStat(stat);
    }

    public void RemoveBonus(StatType stat, StatModifierType type, float value)
    {
        // Tira só uma ocorrência; os outros bônus iguais continuam
        if (!GetBonusList(type, stat).Remove(value))
        {
            Debug.LogWarning($"[PlayerStats] No {type} bonus of {value} on {stat} to remove.");
            return;
        }

        RecalculateStat(stat);
    }

    private void RecalculateStat(StatType stat)
    {
        if (stat == StatType.MaxHealth && healthComponent != null)
            healthComponent.SyncCurrentHealthToMax();

        SyncDebugStats();

        OnStatChanged?.Invoke(stat, CalculateStat(stat));
    }

    // Valor final de qualquer stat: conta dos bônus, depois arredondamento e mínimo
    public float GetCurrentStat(StatType stat)
    {
        return CalculateStat(stat);
    }

    // Conta dos bônus sem arredondamento nem mínimo, a partir de um valor base qualquer
    public float GetStat(StatType stat, float baseValue)
    {
        List<float> overrides = FindBonusList(overrideValues, stat);
        if (overrides != null && overrides.Count > 0)
            return overrides[overrides.Count - 1];

        float flat = 0f;
        List<float> flats = FindBonusList(flatBonuses, stat);
        if (flats != null)
        {
            foreach (float value in flats)
                flat += value;
        }

        float multiplier = 1f;
        List<float> percents = FindBonusList(percentBonuses, stat);
        if (percents != null)
        {
            // Cada porcentagem multiplica a anterior, e nenhuma deixa o valor negativo
            foreach (float percent in percents)
                multiplier *= Mathf.Max(0f, 1f + percent);
        }

        return (baseValue + flat) * multiplier;
    }

    private float CalculateStat(StatType stat)
    {
        return ClampStat(stat, GetStat(stat, GetBaseValue(stat)));
    }

    // O único lugar que diz o valor base de cada stat
    private float GetBaseValue(StatType stat)
    {
        return stat switch
        {
            StatType.MoveSpeed => baseMoveSpeed,
            StatType.MaxHealth => baseMaxHealth,
            StatType.Defense => baseDefense,
            StatType.Damage => baseDamage,
            StatType.AttackSpeed => baseAttackSpeed,
            _ => 0f
        };
    }

    // Arredondamento e mínimo; por padrão o stat não é arredondado e fica no mínimo 0
    private static float ClampStat(StatType stat, float value)
    {
        return stat switch
        {
            StatType.MaxHealth => Mathf.Max(1, Mathf.RoundToInt(value)),
            StatType.Damage => Mathf.Max(1, Mathf.RoundToInt(value)),
            StatType.Defense => Mathf.Max(0, Mathf.RoundToInt(value)),
            _ => Mathf.Max(0f, value)
        };
    }

    private List<float> GetBonusList(StatModifierType type, StatType stat)
    {
        Dictionary<StatType, List<float>> bonuses = type switch
        {
            StatModifierType.Flat => flatBonuses,
            StatModifierType.Percent => percentBonuses,
            _ => overrideValues
        };

        if (!bonuses.TryGetValue(stat, out List<float> list))
        {
            list = new List<float>();
            bonuses[stat] = list;
        }

        return list;
    }

    private static List<float> FindBonusList(Dictionary<StatType, List<float>> bonuses, StatType stat)
    {
        return bonuses.TryGetValue(stat, out List<float> list) ? list : null;
    }

    public int GetMaxHealth() => CurrentMaxHealth;

    public int GetDamage() => CurrentDamage;

    public int GetDefense() => CurrentDefense;

    public float GetAttackSpeed(float baseAttackSpeed)
    {
        return ClampStat(StatType.AttackSpeed, GetStat(StatType.AttackSpeed, baseAttackSpeed));
    }

    private void refreshCurrentStats()
    {
        if (healthComponent != null)
            healthComponent.SyncCurrentHealthToMax();

        SyncDebugStats();
    }

    private void SyncDebugStats()
    {
        debugMoveSpeed = CurrentMoveSpeed;
        debugCurrentHealth = CurrentHealth;
        debugMaxHealth = CurrentMaxHealth;
        debugDefense = CurrentDefense;
        debugDamage = CurrentDamage;
        debugAttackSpeed = CurrentAttackSpeed;
    }
}