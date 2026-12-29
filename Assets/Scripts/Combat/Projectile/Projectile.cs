using UnityEngine;

public abstract class Projectile : MonoBehaviour
{
    protected Rigidbody2D rBody;
    protected Rigidbody2D ownerRigidBody;
    protected DamageSource damageSource;
    protected int damage;

    protected virtual void Awake()
    {
        rBody = GetComponent<Rigidbody2D>();
        damageSource = GetComponent<DamageSource>();
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (ownerRigidBody != null && other.attachedRigidbody == ownerRigidBody) return;

        if (other.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
        else if (other.CompareTag("Hurtbox"))
        {
            Vector2 hitPoint = other.ClosestPoint(transform.position);
            damageSource.TryHit(other, rBody.linearVelocity.normalized, hitPoint, damage);
            Destroy(gameObject);
        }
    }

    public virtual void Launch(Rigidbody2D owner, int shotDamage, float speed, float lifeTime)
    {
        ownerRigidBody = owner;
        damage = shotDamage;

        rBody.linearVelocity = transform.right * speed;
        damageSource.SetOwner(owner != null ? owner.gameObject : null);
        Destroy(gameObject, lifeTime);
    }
}