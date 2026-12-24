using UnityEngine;
using System;

public class Experience : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int baseXpForFirstLevel = 100;
    [SerializeField] private float multiplier = 1.4f;

    [Header("DEBUG (Read Only)")]
    [SerializeField] private int debugLevel;
    [SerializeField] private int debugCurrentXp;
    [SerializeField] private int debugRequiredXp;

    public int Level { get; private set; } = 1;
    public int CurrentXp { get; private set; } = 0;
    public int RequiredXp { get; private set; }

    // Outros sistemas assinam esse evento para reagir ao level up
    public event Action<int> OnLevelUp; // int = novo nível

    private void Awake()
    {
        RequiredXp = CalculateRequiredXp(Level);
        UpdateDebug();
    }

    public void AddXP(int amount)
    {
        CurrentXp += amount;

        // Verifica se subiu mais de um nível de uma vez
        while (CurrentXp >= RequiredXp)
        {
            CurrentXp -= RequiredXp;
            Level++;
            RequiredXp = CalculateRequiredXp(Level);
            OnLevelUp?.Invoke(Level);
        }

        UpdateDebug();
    }

    // XP necessário cresce 1.4x a cada nível
    private int CalculateRequiredXp(int level)
    {
        return Mathf.RoundToInt(baseXpForFirstLevel * Mathf.Pow(multiplier, level - 1));
    }

    private void UpdateDebug()
    {
        debugLevel = Level;
        debugCurrentXp = CurrentXp;
        debugRequiredXp = RequiredXp;
    }
}