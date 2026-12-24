using UnityEngine;
using TMPro;

public class PlayerDeathScreen : PlayerBoundUI
{
    [Header("References")]
    public GameObject deathPanel;

    protected override void Bind(PlayerControl player) => player.Health.OnDeath += ShowDeathScreen;

    protected override void Unbind(PlayerControl player) => player.Health.OnDeath -= ShowDeathScreen;

    private void ShowDeathScreen()
    {
        // Ativa o blur
        GlobalUIBlurController.SetBlurActive(this, true);

        // Exibe o painel
        deathPanel.SetActive(true);

        // Pausa o jogo
        GameManager.Instance.TriggerGameOver();
    }

    public void OnBackToMenuClicked()
    {
        // Remove o blur
        GlobalUIBlurController.SetBlurActive(this, false);

        GameManager.Instance.QuitToMainMenu();
    }
}