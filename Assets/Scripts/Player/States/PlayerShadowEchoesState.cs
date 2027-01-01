using UnityEngine;

// Todos que já Fui (R) do Caligo: liga os ecos e devolve o controle na hora.
// A recarga só começa quando o tempo dos ecos acaba
public class PlayerShadowEchoesState : PlayerAbilityState
{
    private readonly ShadowEchoSettings settings;

    private ShadowEchoGroup currentGroup;
    private bool startsCooldownNow;

    // Com os ecos ativos, o R não faz nada
    public override bool CanUse => currentGroup == null;

    public PlayerShadowEchoesState(PlayerControl player, AbilitySlotType slot, ShadowEchoSettings settings)
        : base(player, slot)
    {
        this.settings = settings;
    }

    public override void Enter()
    {
        startsCooldownNow = !SpawnGroup();
    }

    // Sem travar o player e sem invencibilidade
    public override void Update()
    {
        if (startsCooldownNow)
        {
            startsCooldownNow = false;
            player.Abilities.StartCooldown(slot, this);
        }

        if (player.HasMoveInput)
            player.StartRun();
        else
            player.StartIdle();
    }

    public override void OnReplaced()
    {
        if (currentGroup != null)
        {
            currentGroup.Ended -= HandleGroupEnded;
            currentGroup.Dismiss();
        }

        currentGroup = null;
    }

    // Falso sem prefab: aí a recarga é a normal
    private bool SpawnGroup()
    {
        if (settings == null || settings.strikePrefab == null)
        {
            Debug.LogWarning("[PlayerShadowEchoesState] strikePrefab was not assigned.");
            return false;
        }

        // Objeto novo na cena ativa, que é a da sala: some junto com ela
        currentGroup = new GameObject("Shadow Echoes").AddComponent<ShadowEchoGroup>();
        currentGroup.Ended += HandleGroupEnded;
        currentGroup.Show(player, settings);
        return true;
    }

    private void HandleGroupEnded()
    {
        if (currentGroup != null)
            currentGroup.Ended -= HandleGroupEnded;

        currentGroup = null;

        // Ao fechar o jogo, o player pode já ter sido destruído
        if (player != null)
            player.Abilities.StartCooldown(slot, this);
    }
}
