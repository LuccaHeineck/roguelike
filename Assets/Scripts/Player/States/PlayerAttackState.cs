using UnityEngine;

public class PlayerAttackState : PlayerAbilityState
{
    private readonly PlayerAttackHitboxController hitboxController;
    private readonly MeleeAttackData attackData;
    private readonly int comboHits;

    private float timer;

    private int comboStep;
    private float leftAt = float.NegativeInfinity;
    private bool isChaining;
    private bool hasNotifiedStrike;
    private Vector3 strikePosition;
    private bool IsLastStrike => comboStep >= comboHits - 1;

    // Um golpe único não é final de combo, então usa a duração normal
    private bool IsFinisher => IsLastStrike && comboHits > 1;
    private float StrikeDuration => IsFinisher ? attackData.FinisherDuration : attackData.Duration;
    private int NextStep => IsLastStrike ? 0 : comboStep + 1;

    public PlayerAttackState(PlayerControl player, AbilitySlotType slot, MeleeAttackData attackData, int comboHits)
        : base(player, slot)
    {
        this.attackData = attackData;
        this.comboHits = comboHits;
        hitboxController = player.GetComponent<PlayerAttackHitboxController>();
    }

    // Se o último golpe foi há pouco, continua o combo; senão, volta ao primeiro
    public override void Prepare()
    {
        bool isRecent = Time.time - leftAt <= attackData.ComboMemory;
        comboStep = isRecent ? NextStep : 0;
    }

    public override void Enter()
    {
        player.Face(player.GetAimDirection());

        timer = 0f;
        hasNotifiedStrike = false;
        strikePosition = player.transform.position;

        // Hitbox e desenho saem na mesma direção, para o golpe acertar onde aparece
        hitboxController.StartStrike(player.FacingCardinal);

        player.PlayStrikeAnimation(comboStep);
        AudioManager.TryPlay(attackData.SwingSound);
    }

    public override void Update()
    {
        timer += Time.deltaTime;

        // O passo não é preso em 4 direções: vai exatamente para onde o player mira
        player.MoveVelocity = player.FacingDirection * attackData.GetLungeSpeed(timer);

        // Antes do dash: o golpe conta assim que a hitbox sai, mesmo sem acertar
        NotifyStrike();

        // O dash cancela o golpe a qualquer momento
        if (player.Abilities.TryUse(AbilitySlotType.Movement))
            return;

        if (!IsLastStrike && timer >= attackData.NextStrikeTime && player.Abilities.ConsumePress(slot))
        {
            comboStep++;
            isChaining = true;
            player.StateMachine.ChangeState(this);
            return;
        }

        bool isReleased = timer >= attackData.ReleaseTime;

        // Depois de solto, já pode usar qualquer habilidade ou recomeçar o combo
        if (isReleased && player.Abilities.TryUsePressed())
            return;

        if (isReleased && player.HasMoveInput)
            player.StartRun();
        else if (timer >= StrikeDuration)
            player.StartIdle();
    }

    // Todo golpe de um combo avisa uma vez; o último avisa também o fim do combo.
    // Golpe Único (comboHits 1) não é combo e não avisa
    private void NotifyStrike()
    {
        if (comboHits <= 1 || hasNotifiedStrike || !hitboxController.HasStruck) return;

        hasNotifiedStrike = true;
        StrikeInfo strike = new StrikeInfo(strikePosition, player.FacingDirection, player.FacingCardinal,
            player.SpriteRenderer.flipX, comboStep, attackData, IsFinisher);

        player.NotifyComboStrike(strike);
        if (IsFinisher)
            player.NotifyComboFinished(strike);
    }

    public override void Exit()
    {
        leftAt = Time.time;
        hitboxController.EndStrike();
        player.SpriteRenderer.flipX = false;

        // Entre os golpes do mesmo combo a habilidade ainda não terminou
        if (!isChaining)
            player.Abilities.StartCooldown(slot, this);

        isChaining = false;
    }
}