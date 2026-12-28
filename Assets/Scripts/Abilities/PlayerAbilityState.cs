// Estado do player enquanto ele usa uma habilidade

public abstract class PlayerAbilityState : IState
{
    protected readonly PlayerControl player;
    protected readonly AbilitySlotType slot;

    protected PlayerAbilityState(PlayerControl player, AbilitySlotType slot)
    {
        this.player = player;
        this.slot = slot;
    }

    // Roda só quando a habilidade começa pelo botão, antes do Enter
    public virtual void Prepare() { }
    public abstract void Enter();
    public abstract void Update();
    public virtual void Exit() { }
}