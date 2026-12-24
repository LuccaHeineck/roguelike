using UnityEngine;
using TMPro;

public class PlayerDeathScreen : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private PlayerReference playerReference;
    public GameObject deathPanel;
    private Health playerHealth;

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
        if (playerHealth != null)
            playerHealth.OnDeath -= MostrarTelaMorte;

        playerHealth = player != null ? player.Health : null;

        if (playerHealth == null) return;

        // segue o player novo
        playerHealth.OnDeath += MostrarTelaMorte;
    }

    private void MostrarTelaMorte()
    {
        // Ativa o blur
        GlobalUIBlurController.SetBlurActive(this, true);

        // Exibe o painel
        deathPanel.SetActive(true);

        // Pausa o jogo
        GameManager.Instance.TriggerGameOver();
    }

    public void BotaoVoltarMenu()
    {
        // Remove o blur
        GlobalUIBlurController.SetBlurActive(this, false);

        GameManager.Instance.QuitToMainMenu();
    }
}