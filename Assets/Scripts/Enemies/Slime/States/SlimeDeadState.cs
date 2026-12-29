using UnityEngine;

public class SlimeDeadState : IState
{
    private SlimeControl slime;

    public SlimeDeadState(SlimeControl slime) => this.slime = slime;

    public void Enter()
    {
        // O corpo não deve parar projéteis
        foreach (Collider2D collider in slime.GetComponentsInChildren<Collider2D>())
            collider.enabled = false;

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