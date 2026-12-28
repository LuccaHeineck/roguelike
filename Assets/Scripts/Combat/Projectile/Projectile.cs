using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Rigidbody2D rBody;
    private Rigidbody2D ownerBody;
    private DamageSource damageSource;

    void Awake()
    {
        rBody = GetComponent<Rigidbody2D>();
        damageSource = GetComponent<DamageSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (ownerBody != null && other.attachedRigidbody == ownerBody) return;

        if (other.CompareTag("Wall"))
            Destroy(gameObject);

        if (other.CompareTag("Hurtbox"))
        {
            Health health = other.gameObject.GetComponentInParent<Health>();
            if (health != null) health.TakeDamage(damageSource.Damage);
            Destroy(gameObject);
        }
    }

    public void Launch(float speed, float lifeTime, Rigidbody2D owner)
    {
        rBody.linearVelocity = transform.right * speed;
        ownerBody = owner;
        Destroy(gameObject, lifeTime);
    }

}
