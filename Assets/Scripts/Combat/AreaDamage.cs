using System.Collections.Generic;
using UnityEngine;

// Dano em área, aplicado como um golpe normal em cada inimigo dentro do círculo
public static class AreaDamage
{
    // groundPoint: os pés de quem causa o dano, para a parede proteger mesmo com o tronco por cima dela
    public static void Hit(DamageSource source, Vector2 center, Vector2 groundPoint, float radius, int damage,
        bool usesShadowSound = false)
    {
        if (source == null) return;

        Health ownerHealth = source.Owner.GetComponentInParent<Health>();

        // Sem filtro de layer: a hurtbox do slime fica na layer Enemies
        Collider2D[] colliders = Physics2D.OverlapCircleAll(center, radius);

        // Local, e não estático: um acerto pode disparar outro dano em área no meio deste
        HashSet<Health> hitHealths = new HashSet<Health>();
        foreach (Collider2D collider in colliders)
        {
            if (collider == null || !collider.CompareTag("Hurtbox")) continue;

            Health health = collider.GetComponentInParent<Health>();
            if (health == null || health == ownerHealth) continue;

            // Cada Health leva o golpe uma vez só
            if (!hitHealths.Add(health)) continue;

            if (IsBehindWall(groundPoint, health)) continue;

            Vector2 direction = ((Vector2)health.transform.position - center).normalized;
            if (direction == Vector2.zero)
                direction = Vector2.down;

            source.TryHit(collider, direction, collider.ClosestPoint(center), damage, usesShadowSound);
        }
    }

    // Verdadeiro se uma parede fica entre o ponto no chão e os pés do inimigo
    public static bool IsBehindWall(Vector2 groundPoint, Health health)
    {
        return Physics2D.Linecast(groundPoint, GetFeet(health), LayerMask.GetMask("Walls"));
    }

    // Centro do collider da raiz do inimigo (o objeto do Health): os pés.
    // Não usa transform.root, que pode ser o objeto que agrupa os inimigos da sala
    private static Vector2 GetFeet(Health health)
    {
        return health.TryGetComponent(out Collider2D rootCollider)
            ? (Vector2)rootCollider.bounds.center
            : (Vector2)health.transform.position;
    }
}
