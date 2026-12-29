using UnityEngine;

public class SlimeDeadState : IState
{
    private SlimeControl slime;

    public SlimeDeadState(SlimeControl slime) => this.slime = slime;

    public void Enter()
    {
        slime.BodyCollider.enabled = false;
        slime.Animator.SetBool("isDead", true);
        slime.Rb.linearVelocity = Vector2.zero;
        slime.Agent.speed = 0f;
        slime.Agent.velocity = Vector3.zero;
    }

    public void Update() { }

    public void Exit()
    {
        slime.Animator.SetBool("isDead", false);
    }
}