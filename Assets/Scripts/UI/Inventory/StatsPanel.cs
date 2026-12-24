using System;
using TMPro;
using UnityEngine;

public class StatsPanel : PlayerBoundUI
{
    private PlayerStats playerStats;
    [SerializeField] private TMP_Text leftList, rightList;

    private const string labelMaxHP = "Max hp: ";
    private const string labelHeal = "Heal: ";
    private const string labelDefense = "Defense: ";
    private const string labelMoveSpeed = "Move Speed: ";
    private const string labelDamage = "Damage: ";
    private const string labelAttackSpeed = "Attack Speed: ";
    private const string labelDoubleLF = "\n\n";

    private int maxHP = 0, heal = 0, defense = 0, damage = 0;
    private float moveSpeed = 0f, attackSpeed = 0f;

    protected override void Bind(PlayerControl player)
    {
        playerStats = player.Stats;
        playerStats.OnStatChanged += HandleStatChanged;
        SetStats();
    }

    protected override void Unbind(PlayerControl player)
    {
        playerStats.OnStatChanged -= HandleStatChanged;
        playerStats = null;
    }

    private void HandleStatChanged(StatType stat, float newValue) => SetStats();

    private void SetStats()
    {
        updateStats();
        setLeftList();
        setRightList();
    }

    private void updateStats()
    {
        maxHP = playerStats.CurrentMaxHealth;
        heal = playerStats.CurrentHeal;
        defense = playerStats.CurrentDefense;
        damage = playerStats.CurrentDamage;
        moveSpeed = playerStats.CurrentMoveSpeed;
        attackSpeed = playerStats.CurrentAttackSpeed;
    }

    private void setLeftList()
    {
        string leftListText = "";
        leftListText += labelMaxHP + maxHP + labelDoubleLF;

        leftListText += labelHeal + heal + labelDoubleLF;

        leftListText += labelDefense + defense + labelDoubleLF;

        leftListText += labelMoveSpeed + $"{moveSpeed:F2}";

        leftList.text = leftListText;
    }

    private void setRightList()
    {
        string rightListText = "";
        rightListText += labelDamage + damage + labelDoubleLF;

        rightListText += labelAttackSpeed + $"{attackSpeed:F2}" + labelDoubleLF;

        rightList.text = rightListText;
    }
}
