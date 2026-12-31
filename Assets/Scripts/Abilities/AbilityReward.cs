using UnityEngine;

// Recompensa de uma sala: ao encostar, o player escolhe uma habilidade
public class AbilityReward : MonoBehaviour
{
    [Tooltip("Lista geral, para personagens sem lista própria")]
    [SerializeField] private AbilityPool pool;

    [Header("References")]
    [SerializeField] private PlayerReference playerReference;
    [SerializeField] private RunState runState;
    [SerializeField] private RoomState roomState;

    private PlayerAbilities abilities;
    private bool offered;

    private void Start()
    {
        if (runState.IsRewardClaimed)
        {
            gameObject.SetActive(false);
            return;
        }

        // Espera a sala ser concluída: fica escondida, mas o resto do Start continua
        if (!roomState.IsRewardReleased)
        {
            roomState.OnRewardReleased += Show;
            gameObject.SetActive(false);
        }

        if (playerReference.Player == null) return;

        abilities = playerReference.Player.Abilities;
        abilities.OnAbilityUnlocked += HandleAbilityUnlocked;

        // Já liberada e sem nada a oferecer: conta como pega e não aparece
        if (roomState.IsRewardReleased && !abilities.HasChoice(pool))
            Skip();
    }

    // No OnDestroy, e não no OnDisable: o objeto fica desativado enquanto espera
    private void OnDestroy()
    {
        roomState.OnRewardReleased -= Show;

        if (abilities != null)
            abilities.OnAbilityUnlocked -= HandleAbilityUnlocked;
    }

    private void Show()
    {
        if (abilities != null && !abilities.HasChoice(pool))
        {
            Skip();
            return;
        }

        gameObject.SetActive(true);
    }

    // Sem skill para oferecer: a recompensa conta como pega e fica escondida
    private void Skip()
    {
        runState.ClaimReward();
        gameObject.SetActive(false);
    }

    // Stay, e não Enter: se o player encostar com o inventário aberto, a escolha abre quando ele fechar
    private void OnTriggerStay2D(Collider2D other)
    {
        if (offered || abilities == null) return;
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        // só o corpo do player: slimes, hitboxes e o InteractionDetector não contam
        if (!other.TryGetComponent(out PlayerControl _)) return;

        offered = true;
        if (!abilities.OfferChoice(pool))
            Skip();
    }

    private void HandleAbilityUnlocked(AbilityData ability)
    {
        if (!offered) return;

        runState.ClaimReward();
        gameObject.SetActive(false);
    }
}
