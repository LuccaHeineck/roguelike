using System.Collections.Generic;
using UnityEngine;

// Tela de escolha de habilidade. Abre quando uma recompensa oferece opções ao player
public class AbilitySelectScreen : PlayerBoundUI
{
    [Header("References")]
    [Tooltip("Um filho deste objeto. Se for ele mesmo, a tela nunca abre")]
    [SerializeField] private GameObject screenRoot;
    [SerializeField] private AbilityCard[] cards;

    private PlayerAbilities abilities;

    private void Awake() => screenRoot.SetActive(false);

    protected override void Bind(PlayerControl player)
    {
        abilities = player.Abilities;
        abilities.OnChoiceOffered += Open;
    }

    protected override void Unbind(PlayerControl player)
    {
        abilities.OnChoiceOffered -= Open;
        abilities = null;
    }

    private void Open(IReadOnlyList<AbilityData> options)
    {
        for (int i = 0; i < cards.Length; i++)
        {
            bool hasOption = i < options.Count;
            cards[i].gameObject.SetActive(hasOption);

            if (hasOption)
                cards[i].Setup(options[i], abilities.GetAbility(options[i].slot), Choose);
        }

        screenRoot.SetActive(true);
        GlobalUIBlurController.SetBlurActive(this, true);
        GameManager.Instance.PauseGame();
    }

    private void Choose(AbilityData ability)
    {
        screenRoot.SetActive(false);
        GlobalUIBlurController.SetBlurActive(this, false);
        GameManager.Instance.ResumeGame();

        abilities.Unlock(ability);
    }
}
