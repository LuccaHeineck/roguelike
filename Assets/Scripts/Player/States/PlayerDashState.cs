using System.Threading;
using UnityEngine;

public class PlayerDashState : IState
{
    private PlayerControl player;
    private float timer = 0f;
    private Vector2 initialDirection;

    public PlayerDashState(PlayerControl player) => this.player = player;

    public void Enter()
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
    }

    public void Update()
    {
        timer += Time.deltaTime;
        player.MoveVelocity = initialDirection * (player.DashDistance / player.DashDuration);

        if (timer >= player.DashDuration)
        {
            timer = 0f;
            player.StartIdle();
            return;
        }

    }

    public void Exit()
    {
        player.RegisterDashEnd();
        player.BodyCollider.excludeLayers = 0;
        player.Health.IsDodging = false;
        player.Animator.SetBool("isRunning", false);
    }
}