using UnityEngine;

// Lâmina de Sombra (M2) do Caligo: lança um corte na direção da mira
public class PlayerShadowBladeState : PlayerAbilityState
{
    private readonly ShadowBlade bladePrefab;
    private readonly float damagePercent;
    private readonly float speed;
    private readonly float range;
    private readonly Vector2 size;
    private readonly float releaseTime;
    private readonly float animationDuration;
    private readonly DamageSource source;

    private float timer;

    public PlayerShadowBladeState(PlayerControl player, AbilitySlotType slot, ShadowBlade bladePrefab,
        float damagePercent, float speed, float range, Vector2 size, float releaseTime, float animationDuration)
        : base(player, slot)
    {
        this.bladePrefab = bladePrefab;
        this.damagePercent = damagePercent;
        this.speed = speed;
        this.range = range;
        this.size = size;
        this.releaseTime = releaseTime;
        this.animationDuration = animationDuration;
        source = player.GetComponent<DamageSource>();
    }

    public override void Enter()
    {
        // Com o mouse em cima do player, mantém a direção atual
        player.Face(player.GetAimDirection());
        player.MoveVelocity = Vector2.zero;
        timer = 0f;

        player.PlayStrikeAnimation(0);
        LaunchBlade();
    }

    public override void Update()
    {
        timer += Time.deltaTime;

        // O dash cancela a qualquer momento; a Lâmina já lançada continua voando
        if (player.Abilities.TryUse(AbilitySlotType.Movement))
            return;

        bool isReleased = timer >= releaseTime;

        if (isReleased && player.Abilities.TryUsePressed())
            return;

        if (isReleased && player.HasMoveInput)
            player.StartRun();
        else if (timer >= animationDuration)
            player.StartIdle();
    }

    public override void Exit()
    {
        player.SpriteRenderer.flipX = false;
        player.Abilities.StartCooldown(slot, this);
    }

    private void LaunchBlade()
    {
        if (bladePrefab == null)
        {
            Debug.LogWarning("[PlayerShadowBladeState] bladePrefab was not assigned.");
            return;
        }

        if (source == null)
        {
            Debug.LogWarning("[PlayerShadowBladeState] Player has no DamageSource.");
            return;
        }

        int damage = Mathf.Max(1, Mathf.RoundToInt(source.Damage * damagePercent));
        Vector2 groundOffset = player.transform.TransformVector(player.BodyCollider.offset);

        // Direção exata da mira, sem prender em 4 direções
        ShadowBlade blade = Object.Instantiate(bladePrefab);
        blade.Launch(source, player.transform.position, groundOffset, player.FacingDirection,
            damage, speed, range, size);
    }
}
