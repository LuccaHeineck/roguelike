using UnityEngine;

public class PlayerDashState : PlayerAbilityState
{
    private readonly float distance;
    private readonly float duration;

    private float timer;
    private Vector2 initialDirection;

    public PlayerDashState(PlayerControl player, AbilitySlotType slot, float distance, float duration) : base(player, slot)
    {
        this.distance = distance;
        this.duration = duration;
    }

    public override void Enter()
    {
        timer = 0f;
        initialDirection = player.LastMoveInput;

        player.Animator.SetBool("isRunning", true);
        player.Animator.SetFloat("lastInputX", player.LastMoveInput.x);
        player.Animator.SetFloat("lastInputY", player.LastMoveInput.y);
    }

    public override void Update()
    {
        timer += Time.deltaTime;
        player.Rb.linearVelocity = initialDirection * (distance / duration);

        if (timer >= duration)
            player.StartIdle();
    }

    public override void Exit()
    {
        player.Abilities.StartCooldown(slot, this);
        player.Animator.SetBool("isRunning", false);
    }
}