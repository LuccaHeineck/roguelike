using UnityEngine;

public class PlayerDashState : PlayerAbilityState
{
    private readonly float distance;
    private readonly float duration;
    private readonly SoundData dashSound;

    private float timer;
    private Vector2 initialDirection;

    public PlayerDashState(PlayerControl player, AbilitySlotType slot, float distance, float duration,
        SoundData dashSound = null) : base(player, slot)
    {
        this.distance = distance;
        this.duration = duration;
        this.dashSound = dashSound;
    }

    public override void Enter()
    {
        player.Face(player.MoveDirection);

        timer = 0f;
        initialDirection = player.FacingDirection;

        player.BodyCollider.excludeLayers = LayerMask.GetMask("Enemies");
        player.Health.IsDodging = true;
        player.Animator.SetBool("isRunning", true);
        player.Animator.SetFloat("lastInputX", player.FacingDirection.x);
        player.Animator.SetFloat("lastInputY", player.FacingDirection.y);
        // A animação de corrida usa estes dois; sem eles, o dash que sai do golpe mostra a direção antiga
        player.Animator.SetFloat("InputX", player.FacingDirection.x);
        player.Animator.SetFloat("InputY", player.FacingDirection.y);

        AudioManager.TryPlay(dashSound);
    }

    public override void Update()
    {
        timer += Time.deltaTime;
        player.MoveVelocity = initialDirection * (distance / duration);

        if (timer >= duration)
            player.StartIdle();
    }

    public override void Exit()
    {
        OnDashEnded();
        player.BodyCollider.excludeLayers = 0;
        player.Health.IsDodging = false;
        player.Animator.SetBool("isRunning", false);
    }

    // Por padrão, a recarga começa quando o avanço termina
    protected virtual void OnDashEnded()
    {
        player.Abilities.StartCooldown(slot, this);
    }
}