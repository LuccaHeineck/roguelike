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

    [Tooltip("Alcance maximo do projetil, em unidades.")]
    [SerializeField, Min(0.01f)] private float Range = 15f;

    // ==================== Projectile Information ====================

    [Header("Multi-projectile shot")]

    [Tooltip("Numeros de projeteis criados simultaneamente em um disparo.")]
    [SerializeField, Min(1)] private int NumberOfProjectiles = 1;

    [Tooltip("Distancia em graus entre os projeteis.")]
    [SerializeField] private float DistanceBetweenProjectiles = 15f;

    [Tooltip("Gira toda a dispersao, em graus: anti-horario(+) e horario(-).")]
    [SerializeField] private float Offset = 0f;


    [Tooltip("Ignora a distancia acima e distribui igualmente em 360 graus.")]
    [SerializeField] private bool MaximizeDistance = false;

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

        float angle = MaximizeDistance ? 360f / NumberOfProjectiles : Mathf.Min(DistanceBetweenProjectiles, 360f / NumberOfProjectiles);

        float spread = -NumberOfProjectiles / 2;

        if (NumberOfProjectiles % 2 == 0)
            spread += 0.5f;

        for (int i = 0; i < NumberOfProjectiles; i++)
        {
            Fire(target, spread * angle + Offset);

            spread += 1f;
        }
    }

    private void Fire(Vector2 target, float angle)
    {
        Quaternion spread = Quaternion.Euler(0f, 0f, angle);
        Vector2 origin = FirePoint.position;
        Vector2 rotatedTarget = origin + (Vector2)(spread * (target - origin));

        Projectile projectile = Instantiate(ProjectilePrefab, FirePoint.position, FirePoint.rotation * spread);
        int shotDamage = Mathf.Max(1, Mathf.RoundToInt(ownerDamage.Damage * DamageMultiplier));
        projectile.Launch(ownerBody, shotDamage, Speed, Range, rotatedTarget);
    }
}