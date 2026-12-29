using UnityEngine;

public class RangedWeapon : MonoBehaviour
{
    // ==================== Weapon Information ====================
    [Header("Weapon Information:")]

    [Tooltip("Arraste o objeto na cena que representa o ponto de disparo.")]
    [SerializeField] private Transform FirePoint;

    [Tooltip("Numero de projeteis por minuto.")]
    [SerializeField] private int FireRate = 60;

    private float timeBetweenFires;
    private float nextFireTime = 0;

    // ==================== Projectile Information ====================
    [Header("Projectile Information:")]

    [SerializeField] private Projectile ProjectilePrefab;

    [Tooltip("Multiplicador do dano atual do jogador ao usar este projetil.")]
    [SerializeField] private float DamageMultiplier = 1f;

    [SerializeField, Min(0.01f)] private float Speed = 1f;

    [Tooltip("Em segundos.")]
    [SerializeField, Min(0.01f)] private float Range = 15f;

    // ==================== Owner Information ====================
    private DamageSource ownerDamage;
    private Rigidbody2D ownerBody;

    void Awake()
    {
        timeBetweenFires = 60f / FireRate;
        ownerBody = GetComponentInParent<Rigidbody2D>();
        ownerDamage = GetComponentInParent<DamageSource>();
    }

    public void TryFire(Vector2 target)
    {
        if (Time.time < nextFireTime) return;

        nextFireTime = Time.time + timeBetweenFires;
        Fire(target);
    }

    private void Fire(Vector2 target)
    {
        Projectile projectile = Instantiate(ProjectilePrefab, FirePoint.position, FirePoint.rotation);

        int shotDamage = Mathf.Max(1, Mathf.RoundToInt(ownerDamage.Damage * DamageMultiplier));

        projectile.Launch(ownerBody, shotDamage, Speed, Range, target);
    }
}