using UnityEngine;

public class SlimeAttackState : IState
{
    private SlimeControl slime;

    private float timer;
    private const float attackDuration = 0.73f;

    public SlimeAttackState(SlimeControl slime)
    {
        this.slime = slime;
    }

    public void Enter()
    {
        // Vira para o player antes de atacar
        if (slime.Target != null)
        {
            Vector2 direction = ((Vector2)(slime.Target.position - slime.transform.position)).normalized;

            slime.Animator.SetFloat("moveDirectionX", direction.x);
            slime.Animator.SetFloat("moveDirectionY", direction.y);
        }

        slime.Animator.SetTrigger("Attacking");
        slime.IsAttacking = true;

        timer = 0f;

        slime.Agent.velocity = Vector3.zero;
        slime.Rb.linearVelocity = Vector2.zero;
        slime.Agent.speed = 0f;
    }

    public void Update()
    {
        timer += Time.deltaTime;

        if (timer >= attackDuration)
        {
            slime.StartIdle();
        }
    }

    public void Exit()
    {
        slime.IsAttacking = false;
        slime.attackHitbox.enabled = false;
    }

}