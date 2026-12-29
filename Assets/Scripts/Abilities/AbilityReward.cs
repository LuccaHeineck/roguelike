using UnityEngine;

// Recompensa de uma sala: ao encostar, o player escolhe uma habilidade
public class AbilityReward : MonoBehaviour
{
    [SerializeField] private AbilityPool pool;

    [Header("References")]
    [SerializeField] private PlayerReference playerReference;
    [SerializeField] private RunState runState;

    private PlayerAbilities abilities;
    private bool offered;

    private void Start()
    {
        if (runState.IsRewardClaimed)
        {
            gameObject.SetActive(false);
            return;
        }

        if (playerReference.Player == null) return;

        abilities = playerReference.Player.Abilities;
        abilities.OnAbilityUnlocked += HandleAbilityUnlocked;
    }

    private void OnDestroy()
    {
        if (abilities != null)
            abilities.OnAbilityUnlocked -= HandleAbilityUnlocked;
    }

    // Stay, e não Enter: se o player encostar com o inventário aberto, a escolha abre quando ele fechar
    private void OnTriggerStay2D(Collider2D other)
    {
        if (offered || abilities == null) return;
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        // só o corpo do player: slimes, hitboxes e o InteractionDetector não contam
        if (!other.TryGetComponent(out PlayerControl _)) return;

        offered = true;
        abilities.OfferChoice(pool);
    }

    private void HandleAbilityUnlocked(AbilityData ability)
    {
        if (!offered) return;

        runState.ClaimReward();
        gameObject.SetActive(false);
    }
}
