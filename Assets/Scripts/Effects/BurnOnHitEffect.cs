using UnityEngine;

/* 
 * BurnOnHitEffect é uma classe que aplica o BurnEffect quando o player dá um hit
 * Ele seta os valores do burn e em seu "onHitDealt" atribui o BurnEffect no health da entidade e aplica o burn
 * Cada cópia soma stacksPerProc por acerto. O dano da queimadura vem por TakeDamage, então não conta como golpe
 */

[CreateAssetMenu(fileName = "BurnOnHitEffect", menuName = "Game/Effects/Burn On Hit")]
public class BurnOnHitEffect : PassiveEffect
{
    [SerializeField, Range(0f, 1f)] private float procChance = 1f;
    [SerializeField, Min(1)] private int damagePerTick = 1;
    [SerializeField, Min(0.05f)] private float tickInterval = 1f;
    [SerializeField, Min(0.05f)] private float duration = 3f;
    [SerializeField, Min(1)] private int maxStacks = 5;
    [SerializeField, Min(1)] private int stacksPerProc = 1;

    // Ex.: "25% de chance de queimar: 5 de dano por segundo, por 3 segundos"
    public override string Description
    {
        get
        {
            string chance = StatModifier.FormatNumber(procChance * 100f);
            string damagePerSecond = StatModifier.FormatNumber(damagePerTick / tickInterval);
            string seconds = StatModifier.FormatNumber(duration);
            string secondsWord = Mathf.Approximately(duration, 1f) ? "segundo" : "segundos";

            return $"{chance}% de chance de queimar: {damagePerSecond} de dano por segundo, por {seconds} {secondsWord}";
        }
    }

    public override PassiveEffectInstance CreateInstance()
    {
        return new BurnOnHitEffectInstance(this);
    }

    // Fica dentro do efeito, então lê os campos privados dele direto
    private class BurnOnHitEffectInstance : PassiveEffectInstance
    {
        private readonly BurnOnHitEffect effect;

        public BurnOnHitEffectInstance(BurnOnHitEffect effect)
        {
            this.effect = effect;
        }

        public override void OnHitDealt(PassiveEffectContext context, HitEventData hitData)
        {
            if (hitData.TargetHealth == null || hitData.TargetHealth.IsDead)
            {
                return;
            }

            if (Random.value > effect.procChance)
            {
                return;
            }

            BurnEffect burnEffect = hitData.TargetHealth.GetComponent<BurnEffect>();
            if (burnEffect == null)
            {
                burnEffect = hitData.TargetHealth.gameObject.AddComponent<BurnEffect>();
            }

            burnEffect.ApplyOrRefreshBurn(
                effect.damagePerTick,
                effect.tickInterval,
                effect.duration,
                effect.maxStacks,
                effect.stacksPerProc * Copies);
        }
    }
}