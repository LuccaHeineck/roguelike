using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIHPBar : PlayerBoundUI
{
    [Header("Referências")]
    public Image hpBarFill;
    public TextMeshProUGUI txtHP;
    private PlayerStats playerStats;

    protected override void Bind(PlayerControl player)
    {
        playerStats = player.Stats;
        playerStats.OnHealthChanged += OnHealthChanged;
        AtualizarBarra();
    }

    protected override void Unbind(PlayerControl player)
    {
        playerStats.OnHealthChanged -= OnHealthChanged;
        playerStats = null;
    }

    private void Start()
    {
        AtualizarBarra();
    }

    private void AtualizarBarra()
    {
        if (playerStats == null) return;

        int currentHealth = playerStats.CurrentHealth;
        int maxHealth = Mathf.Max(1, playerStats.CurrentMaxHealth);

        float progresso = (float)currentHealth / maxHealth;
        hpBarFill.fillAmount = progresso;

        if (txtHP != null)
            txtHP.text = $"{currentHealth}/{maxHealth}";
    }

    private void OnHealthChanged(int currentHealth, int maxHealth)
    {
        AtualizarBarra();
    }
}