using UnityEngine;

public interface IDefenseProvider
{
    int GetDefense();
}

public class DamageDealer : MonoBehaviour
{
    private DamageSource damageSource;
    private ItemEffectController sourceEffectController;

    private void Awake()
    {
        damageSource = GetComponentInParent<DamageSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Previne a entidade de se atacar
        if (other.transform.root == transform.root) return;

        if (!other.CompareTag("Hurtbox")) return;

        Health health = other.GetComponentInParent<Health>();

        if (health != null)
        {
            IDefenseProvider defenseProvider = health.GetComponent<IDefenseProvider>();
            int defense = defenseProvider != null
                ? Mathf.Max(0, defenseProvider.GetDefense())
                : 0;
            int finalDamage = Mathf.Max(1, damageSource.Damage - defense);

            Vector2 hitPoint = other.ClosestPoint(transform.position);
            Vector2 direction = (health.transform.position - damageSource.transform.position).normalized;

            health.TakeHit(new HitInfo(finalDamage, direction, hitPoint));

            sourceEffectController = ResolveSourceEffectController();
            if (sourceEffectController != null)
            {
                HitEventData hitEvent = new HitEventData(health, other, finalDamage, hitPoint);
                sourceEffectController.NotifyHitDealt(hitEvent);
            }
        }
    }

    private ItemEffectController ResolveSourceEffectController()
    {
        ItemEffectController controller = transform.root.GetComponent<ItemEffectController>();
        if (controller != null)
        {
            return controller;
        }

        controller = GetComponentInParent<ItemEffectController>();
        if (controller != null)
        {
            return controller;
        }

        return GetComponentInChildren<ItemEffectController>();
    }
}