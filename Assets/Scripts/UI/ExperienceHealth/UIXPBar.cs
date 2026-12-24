using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIXPBar : PlayerBoundUI
{
    [Header("Referências")]
    private Experience experience;
    public Image xpBarFill;
    public TextMeshProUGUI txtXP;
    public TextMeshProUGUI txtNivel;

    protected override void Bind(PlayerControl player)
    {
        experience = player.GetComponent<Experience>();
        experience.OnLevelUp += AtualizarNivel;
        AtualizarNivel(experience.Nivel);
    }

    protected override void Unbind(PlayerControl player)
    {
        experience.OnLevelUp -= AtualizarNivel;
        experience = null;
    }

    private void Update()
    {
        AtualizarBarra();
    }

    private void AtualizarBarra()
    {
        if (experience == null) return;

        float progresso = (float)experience.XpAtual / experience.XpNecessario;
        xpBarFill.fillAmount = progresso;

        txtXP.text = $"{experience.XpAtual}/{experience.XpNecessario}";
    }


    public void AtualizarNivel(int novoNivel)
    {
        txtNivel.text = $"{novoNivel}";
    }

    private void Start()
    {
        AtualizarBarra();
    }
}