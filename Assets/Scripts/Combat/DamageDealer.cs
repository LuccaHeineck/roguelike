using UnityEngine;

public interface IDefenseProvider
{
    int GetDefense();
}

public class DamageDealer : MonoBehaviour
{
    private DamageSource damageSource;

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
        if (health == null) return;

        Vector2 hitPoint = other.ClosestPoint(transform.position);
        Vector2 direction = (health.transform.position - damageSource.transform.position).normalized;

        damageSource.TryHit(other, direction, hitPoint);
    }
}
