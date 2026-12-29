using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

// Tela de escolha de habilidade. Abre quando uma recompensa oferece opções ao player
public class AbilitySelectScreen : PlayerBoundUI
{
    [Header("References")]
    [Tooltip("Um filho deste objeto. Se for ele mesmo, a tela nunca abre")]
    [SerializeField] private GameObject screenRoot;
    [SerializeField] private AbilityCard[] cards;

    private PlayerAbilities abilities;

    private void Awake() => screenRoot.SetActive(false);

    protected override void OnEnable()
    {
        base.OnEnable();
        GameManager.Instance.OnStateChanged += HandleStateChanged;
    }

    protected override void OnDisable()
    {
        GameManager.Instance.OnStateChanged -= HandleStateChanged;
        base.OnDisable();
    }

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

        ClearSelection();
        screenRoot.SetActive(true);
        GlobalUIBlurController.SetBlurActive(this, true);
        GameManager.Instance.PauseGame();
    }

    private void Choose(AbilityData ability)
    {
        Close();
        GameManager.Instance.ResumeGame();

        abilities.Unlock(ability);
    }

    private void Close()
    {
        ClearSelection();
        screenRoot.SetActive(false);
        GlobalUIBlurController.SetBlurActive(this, false);
    }

    // Se o player morrer com a escolha aberta, ela fecha para não despausar o jogo depois
    private void HandleStateChanged(GameManager.GameState newState)
    {
        if (newState == GameManager.GameState.GameOver && screenRoot.activeSelf)
            Close();
    }

    // O card clicado continua selecionado, e o Enter o escolheria de novo na próxima recompensa
    private static void ClearSelection() => EventSystem.current.SetSelectedGameObject(null);
}
