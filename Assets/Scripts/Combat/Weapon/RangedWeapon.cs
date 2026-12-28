using UnityEngine;

public class RangedWeapon : MonoBehaviour
{
    [Header("Weapon Information:")]
    [Tooltip("Arraste o objeto na cena que representa o ponto de disparo.")]
    [SerializeField] private Transform FirePoint;

    [Tooltip("Numero de projeteis por minuto.")]
    [SerializeField] private int FireRate = 60;

    private float timeBetweenFires;
    private float nextFireTime = 0;

    [Header("Projectile Information:")]
    [SerializeField] private Projectile ProjectilePrefab;
    [SerializeField] private float Speed = 1f;

    [Tooltip("Em segundos.")]
    [SerializeField] private float LifeTime = 10f;

    private Rigidbody2D ownerBody;


    void Awake()
    {
        timeBetweenFires = 60f / FireRate;
        ownerBody = GetComponentInParent<Rigidbody2D>();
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
        Projectile projectile = Instantiate(ProjectilePrefab, FirePoint.transform.position, FirePoint.transform.rotation);
        projectile.Launch(Speed, LifeTime, ownerBody);
    }
}
