// Cura na hora e devolve o controle ao player
public class PlayerHealState : PlayerAbilityState
{
    private readonly int amount;

    public PlayerHealState(PlayerControl player, AbilitySlotType slot, int amount) : base(player, slot)
    {
        this.amount = amount;
    }

    public override void Enter() => player.Health.Heal(amount);

    public override void Update()
    {
        player.Abilities.StartCooldown(slot, this);

        if (player.HasMoveInput)
            player.StartRun();
        else
            player.StartIdle();
    }
}
