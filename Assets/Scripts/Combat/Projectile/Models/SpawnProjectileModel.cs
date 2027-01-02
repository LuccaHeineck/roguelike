using UnityEngine;
using System.Collections.Generic;

public class SpawnProjectileModel : Projectile
{
    [Tooltip("Tamanho do projetil spawnado.")]
    [SerializeField] private Vector2 Scale = new Vector2(1f, 1f);

    [Tooltip("Tempo ate o projetil surgir de fato.")]
    [SerializeField] private float SpawnTimer = 1;

    [Tooltip("Tempo que o projetil fica no chao ate sumir.")]
    [SerializeField] private float Duration = 3;

    [Tooltip("Tempo ate o projetil sumir de fato.")]
    [SerializeField] private float DespawnTimer = 1;

    [SerializeField] private bool DamageUntilDisapears = false;
    [SerializeField] private bool DestroyOnHit = false;

    private float timeItSpawned;
    private Collider2D areaCollider;
    private bool exploded;
    private readonly HashSet<Collider2D> hitTargets = new HashSet<Collider2D>();

    // =========== Logica de aparecimento e de desaparecimento ===========

    private void awakeSpawnAndDespawn()
    {
        transform.localScale = new Vector3(0f, 0f, 0f);
    }

    protected void Update()
    {
        float elapsed = Time.time - timeItSpawned;
        Vector3 fullScale = new Vector3(Scale.x, Scale.y, 1f);
        Vector3 zeroScale = new Vector3(0f, 0f, 1f);

        if (elapsed < SpawnTimer)
            transform.localScale = Vector3.Lerp(zeroScale, fullScale, elapsed / SpawnTimer);
        else if (elapsed < SpawnTimer + Duration)
            transform.localScale = fullScale;
        else
            transform.localScale = Vector3.Lerp(fullScale, zeroScale, (elapsed - SpawnTimer - Duration) / DespawnTimer);

        if (!exploded && elapsed >= SpawnTimer) Explode();
    }

    // ===================================================================

    protected override void Awake()
    {
        base.Awake();
        timeItSpawned = Time.time;
        areaCollider = GetComponent<Collider2D>();
        awakeSpawnAndDespawn();
    }

    public override void Launch(Rigidbody2D owner, int shotDamage, float speed, float range, Vector2 target)
    {
        base.Launch(owner, shotDamage, speed, range, target);

        Vector2 start = transform.position;
        transform.position = start + Vector2.ClampMagnitude(target - start, range);
        transform.rotation = Quaternion.identity;

        Destroy(gameObject, SpawnTimer + Duration + DespawnTimer);
    }

    protected override void OnTriggerEnter2D(Collider2D other) { }

    private void Explode()
    {
        exploded = true;
        Physics2D.SyncTransforms();

        var filter = new ContactFilter2D { useTriggers = true };
        var results = new List<Collider2D>();
        areaCollider.Overlap(filter, results);

        foreach (Collider2D other in results)
            TryDamage(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (exploded && DamageUntilDisapears) TryDamage(other);
    }

    private void TryDamage(Collider2D other)
    {
        if (DestroyOnHit && hitTargets.Count > 0) return;
        if (ownerRigidBody != null && other.attachedRigidbody == ownerRigidBody) return;
        if (!other.CompareTag("Hurtbox") || !hitTargets.Add(other)) return;

        Vector2 hitPoint = other.ClosestPoint(transform.position);
        Vector2 direction = ((Vector2)other.bounds.center - (Vector2)transform.position).normalized;
        damageSource.TryHit(other, direction, hitPoint, damage);

        if (DestroyOnHit) Destroy(gameObject);
    }


}
