using UnityEngine;

// Memória do Corpo: um pouco depois do fim do combo, uma sombra repete o último golpe
[CreateAssetMenu(fileName = "BodyMemoryEffect", menuName = "Game/Effects/Body Memory")]
public class BodyMemoryEffect : PassiveEffect
{
    [Tooltip("Sombra que repete o golpe")]
    [SerializeField] private ShadowStrike shadowPrefab;
    [Tooltip("Segundos entre o golpe do player e o da sombra")]
    [SerializeField, Min(0f)] private float delay = 0.3f;
    [Tooltip("Dano da sombra, em fração do dano do player (1 = 100%)")]
    [SerializeField, Min(0f)] private float damagePercent = 1f;

    [Header("Posição")]
    [Tooltip("Distância mínima para o lado do golpe")]
    [SerializeField, Min(0f)] private float minSideOffset = 0.6f;
    [Tooltip("Distância máxima para o lado do golpe")]
    [SerializeField, Min(0f)] private float maxSideOffset = 1f;
    [Tooltip("Distância à frente, na direção do golpe")]
    [SerializeField, Min(0f)] private float forwardOffset = 0.5f;

    public override string Description
    {
        get
        {
            string percent = StatModifier.FormatNumber(damagePercent * 100f);
            return $"Ao fim de um combo, uma sombra repete o último golpe com {percent}% do dano";
        }
    }

    public override PassiveEffectInstance CreateInstance()
    {
        return new BodyMemoryEffectInstance(this);
    }

    private class BodyMemoryEffectInstance : PassiveEffectInstance
    {
        private readonly BodyMemoryEffect effect;

        private PlayerControl player;
        private StrikeInfo pendingStrike;
        private bool hasPending;
        private float timer;
        // Lado da próxima sombra: 1 ou -1, alternando. 0 = ainda não sorteado
        private int nextSide;

        public BodyMemoryEffectInstance(BodyMemoryEffect effect)
        {
            this.effect = effect;
        }

        public override void OnApply(PassiveEffectContext context)
        {
            player = context.PlayerControl;
            if (player == null) return;

            player.OnComboFinished += HandleComboFinished;
            player.OnTeleported += DiscardPending;
        }

        public override void OnRemove(PassiveEffectContext context)
        {
            if (player != null)
            {
                player.OnComboFinished -= HandleComboFinished;
                player.OnTeleported -= DiscardPending;
            }

            DiscardPending();
        }

        // deltaTime do jogo: com o jogo pausado, a espera também para
        public override void OnTick(PassiveEffectContext context, float deltaTime)
        {
            if (!hasPending) return;

            timer += deltaTime;
            if (timer < effect.delay) return;

            hasPending = false;
            SpawnShadow();
        }

        private void HandleComboFinished(StrikeInfo strike)
        {
            pendingStrike = strike;
            hasPending = true;
            timer = 0f;
        }

        // Na troca de sala, o golpe guardado é de outro lugar
        private void DiscardPending()
        {
            hasPending = false;
        }

        private void SpawnShadow()
        {
            if (player == null || player.Health == null || player.Health.IsDead) return;

            if (effect.shadowPrefab == null)
            {
                Debug.LogWarning("[BodyMemoryEffect] shadowPrefab was not assigned.");
                return;
            }

            DamageSource source = player.GetComponent<DamageSource>();
            if (source == null)
            {
                Debug.LogWarning("[BodyMemoryEffect] Player has no DamageSource.");
                return;
            }

            // Dano de agora: vale o que o player tiver no momento da sombra
            int damage = Mathf.Max(1, Mathf.RoundToInt(source.Damage * effect.damagePercent));
            StrikeInfo strike = pendingStrike;
            StrikeInfo shadowStrike = new StrikeInfo(PickPosition(strike), strike.Direction, strike.Cardinal,
                strike.FlipX, strike.ComboStep, strike.AttackData);

            Object.Instantiate(effect.shadowPrefab).Show(player, shadowStrike, damage);
        }

        // Ao lado e um pouco à frente do golpe, para não ficar escondida atrás do player
        private Vector3 PickPosition(StrikeInfo strike)
        {
            if (nextSide == 0)
                nextSide = Random.value < 0.5f ? 1 : -1;

            int side = nextSide;
            nextSide = -nextSide;

            // Aceita min maior que max
            float minOffset = Mathf.Min(effect.minSideOffset, effect.maxSideOffset);
            float maxOffset = Mathf.Max(effect.minSideOffset, effect.maxSideOffset);
            float sideOffset = Random.Range(minOffset, maxOffset);

            Vector2 forward = strike.Direction * effect.forwardOffset;
            Vector2 perpendicular = new Vector2(-strike.Direction.y, strike.Direction.x);

            // Pés do player no golpe: a parede é testada no chão
            Vector2 groundOffset = player.transform.TransformVector(player.BodyCollider.offset);
            Vector2 feet = (Vector2)strike.Position + groundOffset;
            int wallMask = LayerMask.GetMask("Walls");

            // Tenta o lado da vez, depois o outro; com parede nos dois, fica no lugar do golpe
            for (int attempt = 0; attempt < 2; attempt++)
            {
                Vector2 offset = forward + perpendicular * (side * sideOffset);
                if (!Physics2D.Linecast(feet, feet + offset, wallMask))
                    return strike.Position + (Vector3)offset;

                side = -side;
            }

            return strike.Position;
        }
    }
}
