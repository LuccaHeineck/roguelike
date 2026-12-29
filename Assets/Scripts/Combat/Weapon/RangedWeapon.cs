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

    [SerializeField] private StraightProjectileModel ProjectilePrefab;

    [Tooltip("Multiplicador do dano atual do jogador ao usar este projetil.")]
    [SerializeField] float DamageMultiplier = 1f;

    [SerializeField] private float Speed = 1f;

    [Tooltip("Em segundos.")]
    [SerializeField] private float LifeTime = 10f;

    private DamageSource ownerDamage;

    // ==================== ====================
    private Rigidbody2D ownerBody;


    void Awake()
    {
        timeBetweenFires = 60f / FireRate;
        ownerBody = GetComponentInParent<Rigidbody2D>();

        ownerDamage = GetComponentInParent<DamageSource>();
    }

    // Update is called once per frame
    public void TryFire()
    {
        if (nextFireTime <= Time.time)
        {
            nextFireTime = Time.time + timeBetweenFires;
            Fire();
        }
    }

    private void Fire()
    {
        StraightProjectileModel projectile = Instantiate(ProjectilePrefab, FirePoint.position, FirePoint.rotation);

        int shotDamage = Mathf.Max(1, Mathf.RoundToInt(ownerDamage.Damage * DamageMultiplier));

        projectile.Launch(ownerBody, shotDamage, Speed, LifeTime);
    }
}
