using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Rigidbody2D rBody;
    private Rigidbody2D ownerBody;

    void Awake()
    {
        rBody = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // TODO: aplicar dano em collision.collider
        if (ownerBody != null && other.attachedRigidbody == ownerBody) return;

        if (other.CompareTag("Hurtbox") || other.CompareTag("TilemapWalls"))
            Destroy(gameObject);
    }

    public void Launch(float speed, float lifeTime, Rigidbody2D owner)
    {
        rBody.linearVelocity = transform.right * speed;
        ownerBody = owner;
        Destroy(gameObject, lifeTime);
    }

}
