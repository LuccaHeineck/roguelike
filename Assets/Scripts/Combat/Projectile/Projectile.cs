using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float Speed = 1f;
    [SerializeField] private float LifeTime = 1f; // (Segundos)
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rb.linearVelocity = transform.right * Speed; // transform.right -> sera trocado pela direcao do mouse a obtida partir de Weapon
        Destroy(gameObject, LifeTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
    }
}
