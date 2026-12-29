using UnityEngine;

public class PlayerIdleState : IState
{
    private PlayerControl player;

    public PlayerIdleState(PlayerControl player) => this.player = player;

    public void Enter()
    {
        player.MoveVelocity = Vector2.zero;
        player.Animator.SetBool("isRunning", false);
        player.Animator.SetFloat("lastInputX", player.FacingCardinal.x);
        player.Animator.SetFloat("lastInputY", player.FacingCardinal.y);
    }

    public void Update()
    {
        if (player.Abilities.TryUsePressed())
            return;

        if (player.HasMoveInput)
            player.StartRun();
    }

    public void Exit() { }
}