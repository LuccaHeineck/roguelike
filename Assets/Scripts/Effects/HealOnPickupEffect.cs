using UnityEngine;

/*
 * HealOnPickupEffect cura o player uma vez a cada cópia que ele ganha.
 * Perder uma cópia não tira a vida curada.
 */

[CreateAssetMenu(fileName = "HealOnPickupEffect", menuName = "Game/Effects/Heal On Pickup")]
public class HealOnPickupEffect : PassiveEffect
{
    [SerializeField, Min(1)] private int healAmount = 20;

    // Ex.: "Cura 20 de vida ao pegar"
    public override string Description => $"Cura {healAmount} de vida ao pegar";

    public override PassiveEffectInstance CreateInstance()
    {
        return new HealOnPickupEffectInstance(healAmount);
    }

    private class HealOnPickupEffectInstance : PassiveEffectInstance
    {
        private readonly int healAmount;

        public HealOnPickupEffectInstance(int healAmount)
        {
            this.healAmount = Mathf.Max(1, healAmount);
        }

        public override void OnCopiesChanged(PassiveEffectContext context, int change)
        {
            if (change <= 0 || context.Health == null)
            {
                return;
            }

            context.Health.Heal(healAmount * change);
        }
    }
}
