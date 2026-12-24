using UnityEngine;
using TMPro;

public class PlayerDeathScreen : PlayerBoundUI
{
    [Header("Referências")]
    public GameObject deathPanel;

    protected override void Bind(PlayerControl player) => player.Health.OnDeath += MostrarTelaMorte;

    protected override void Unbind(PlayerControl player) => player.Health.OnDeath -= MostrarTelaMorte;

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