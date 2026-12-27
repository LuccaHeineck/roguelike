using UnityEngine;

public class PlayerAttackState : IState
{
    private PlayerControl player;
    private PlayerAttackHitboxController hitboxController;

    private float timer;
    private const float attackDuration = 0.54f;

    private int comboStep;
    private bool comboQueued;
    private const int maxComboStep = 2;

    public PlayerAttackState(PlayerControl player, int step = 0)
    {
        this.player = player;
        this.comboStep = step;
        hitboxController = player.GetComponent<PlayerAttackHitboxController>();
    }

    public void Enter()
    {
        player.Face(player.GetAimDirection());

        comboQueued = false;
        timer = 0f;

        // Hitbox e desenho saem na mesma direção, para o golpe acertar onde aparece
        hitboxController.SetDirection(player.FacingCardinal);

        player.Animator.SetFloat("lastInputX", player.FacingCardinal.x);
        player.Animator.SetFloat("lastInputY", player.FacingCardinal.y);

        // Golpes para cima e para baixo espelham conforme o lado da mira.
        // O desenho original de cima serve para a esquerda; o de baixo, para a direita
        bool flipUp = player.FacingCardinal.y > 0f && player.FacingDirection.x > 0f;
        bool flipDown = player.FacingCardinal.y < 0f && player.FacingDirection.x < 0f;
        player.SpriteRenderer.flipX = flipUp || flipDown;

        player.Animator.SetInteger("ComboStep", comboStep);
        player.Animator.SetTrigger("Attacking");
    }

    public void Update()
    {
        timer += Time.deltaTime;

        // O passo não é preso em 4 direções: vai exatamente para onde o player mira
        player.Rb.linearVelocity = player.FacingDirection * player.AttackData.GetLungeSpeed(timer);

        if (player.AttackPressed && !comboQueued)
        {
            comboQueued = true;
            player.ConsumeAttack();
        }

        if (timer >= attackDuration)
        {
            if (comboQueued && comboStep < maxComboStep - 1)
            {
                comboStep++;
                player.StateMachine.ChangeState(player.AttackState);
                return;
            }

            if (player.HasMoveInput)
                player.StartRun();
            else
                player.StartIdle();
        }
    }

    public void Exit()
    {
        player.ConsumeAttack();
        player.SpriteRenderer.flipX = false;
    }

    public void ResetCombo() => comboStep = 0;
}