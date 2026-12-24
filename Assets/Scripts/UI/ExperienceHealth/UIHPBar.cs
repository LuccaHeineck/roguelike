using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIHPBar : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private PlayerReference playerReference;
    public Image hpBarFill;
    public TextMeshProUGUI txtHP;
    private PlayerStats playerStats;

    private void OnEnable()
    {
        playerReference.OnPlayerChanged += HandlePlayerChanged;
        HandlePlayerChanged(playerReference.Player);
    }

    private void OnDisable()
    {
        playerReference.OnPlayerChanged -= HandlePlayerChanged;
        HandlePlayerChanged(null);
    }

    private void HandlePlayerChanged(PlayerControl player)
    {
        // solta o player antigo
        if (playerStats != null)
            playerStats.OnHealthChanged -= OnHealthChanged;

        playerStats = player != null ? player.Stats : null;

        if (playerStats == null) return;

        // segue o player novo
        playerStats.OnHealthChanged += OnHealthChanged;
        AtualizarBarra();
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