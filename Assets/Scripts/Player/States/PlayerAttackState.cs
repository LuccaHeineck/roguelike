using UnityEngine;

public class PlayerAttackState : PlayerAbilityState
{
    private readonly PlayerAttackHitboxController hitboxController;
    private readonly float hitDuration;
    private readonly int comboHits;

    private float timer;
    private int comboStep;
    private bool comboQueued;

    public PlayerAttackState(PlayerControl player, AbilitySlotType slot, float hitDuration, int comboHits)
        : base(player, slot)
    {
        this.hitDuration = hitDuration;
        this.comboHits = comboHits;
        hitboxController = player.GetComponent<PlayerAttackHitboxController>();
    }

    // O Enter também roda entre os golpes, então o combo só zera aqui
    public override void Prepare() => comboStep = 0;

    public override void Enter()
    {
        comboQueued = false;
        timer = 0f;

        hitboxController.SetDirection(player.LastMoveInput);

        player.Animator.SetFloat("lastInputX", player.LastMoveInput.x);
        player.Animator.SetFloat("lastInputY", player.LastMoveInput.y);

        player.Animator.SetInteger("ComboStep", comboStep);
        player.Animator.SetTrigger("Attacking");
    }

    public override void Update()
    {
        timer += Time.deltaTime;

        player.Rb.linearVelocity = player.Rb.linearVelocity * 0.99f;

        if (!comboQueued && player.Abilities.ConsumePress(slot))
            comboQueued = true;

        if (timer < hitDuration) return;

        if (comboQueued && comboStep < comboHits - 1)
        {
            comboStep++;
            player.StateMachine.ChangeState(this);
            return;
        }

        player.Abilities.StartCooldown(slot, this);

        if (player.HasMoveInput)
            player.StartRun();
        else
            player.StartIdle();
    }

    public override void Exit() => player.Abilities.ConsumePress(slot);
}