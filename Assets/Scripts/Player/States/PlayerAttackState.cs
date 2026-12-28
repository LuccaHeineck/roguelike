using UnityEngine;

public class PlayerAttackState : IState
{
    private PlayerControl player;
    private PlayerAttackHitboxController hitboxController;

    private float timer;

    private int comboStep;
    private float leftAt = float.NegativeInfinity;
    private const int maxComboStep = 2;
    private bool IsLastStrike => comboStep >= maxComboStep - 1;
    private int NextStep => IsLastStrike ? 0 : comboStep + 1;

    public PlayerAttackState(PlayerControl player, int step = 0)
    {
        this.player = player;
        this.comboStep = step;
        hitboxController = player.GetComponent<PlayerAttackHitboxController>();
    }

    public void Enter()
    {
        player.Face(player.GetAimDirection());

        timer = 0f;

        // Hitbox e desenho saem na mesma direção, para o golpe acertar onde aparece
        hitboxController.StartStrike(player.FacingCardinal);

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
        player.MoveVelocity = player.FacingDirection * player.AttackData.GetLungeSpeed(timer);

        // O dash cancela o golpe a qualquer momento
        if (player.DashPressed)
        {
            player.StartDash();
            return;
        }

        bool isReleased = timer >= player.AttackData.ReleaseTime;

        // O último golpe só recomeça o combo depois de solto
        bool canStrikeAgain = IsLastStrike ? isReleased : timer >= player.AttackData.NextStrikeTime;

        if (canStrikeAgain && player.AttackPressed)
        {
            player.ConsumeAttack();
            comboStep = NextStep;
            player.StateMachine.ChangeState(player.AttackState);
            return;
        }

        if (isReleased && player.HasMoveInput)
            player.StartRun();
        else if (timer >= player.AttackData.Duration)
            player.StartIdle();
    }

    public void Exit()
    {
        leftAt = Time.time;
        hitboxController.EndStrike();
        player.SpriteRenderer.flipX = false;
    }

    // Se o último golpe foi há pouco, continua o combo; senão, volta ao primeiro
    public void ChooseStrike()
    {
        bool isRecent = Time.time - leftAt <= player.AttackData.ComboMemory;
        comboStep = isRecent ? NextStep : 0;
    }
}