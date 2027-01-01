using System.Collections.Generic;
using UnityEngine;

// Onde surgem as sombras que golpeiam: os ecos do R em volta do alvo e a sombra da passiva
public static class EchoPlacement
{
    // Na direção do golpe: o alvo precisa estar a menos de ~75 graus da mira
    private const float MinTargetDot = 0.25f;
    private const float LateralOffset = 0.8f;
    private const float GapStep = 0.25f;
    // Folga antes da parede quando nenhum lugar em volta do player está livre
    private const float WallMargin = 0.25f;

    // Reaproveitadas: nenhuma consulta de física aloca por golpe
    private static readonly List<Collider2D> results = new List<Collider2D>();
    private static readonly Vector2[] sides = new Vector2[4];
    private static readonly float[] laterals = { 0f, LateralOffset, -LateralOffset };
    private static readonly Vector2[] playerOffsets = new Vector2[3];

    private static int WallMask => LayerMask.GetMask("Walls");

    // Health vivo mais próximo, na direção do golpe e sem parede no meio
    public static bool TryFindTarget(PlayerControl player, Vector2 strikeDirection, float range,
        out Health target, out Collider2D hurtbox)
    {
        target = null;
        hurtbox = null;

        Vector2 origin = player.transform.position;
        Vector2 feet = GetFeet(player, origin);
        float bestDistance = float.PositiveInfinity;

        ContactFilter2D filter = ContactFilter2D.noFilter;
        filter.useTriggers = true;
        Physics2D.OverlapCircle(origin, range, filter, results);

        foreach (Collider2D collider in results)
        {
            if (collider == null || !collider.CompareTag("Hurtbox")) continue;

            Health health = collider.GetComponentInParent<Health>();
            if (health == null || health.IsDead || health == player.Health) continue;

            Vector2 toTarget = collider.ClosestPoint(origin) - origin;
            float distance = toTarget.magnitude;
            if (distance > range || distance >= bestDistance) continue;

            // Encostado no player conta como na frente
            if (distance > 0.001f && Vector2.Dot(toTarget / distance, strikeDirection) <= MinTargetDot) continue;

            if (AreaDamage.IsBehindWall(feet, health)) continue;

            bestDistance = distance;
            target = health;
            hurtbox = collider;
        }

        return target != null;
    }

    // Lugar do eco em volta do alvo. Eco 0 e 1 nos lados do golpe, eco 2 de frente para o player.
    // Prefere um lugar livre longe dos outros ecos; sem nenhum, o livre mais afastado deles.
    // Falso se nenhum lugar estiver livre
    public static bool TryPlaceAroundTarget(PlayerControl player, Collider2D hurtbox, Vector2 strikeDirection,
        int echoIndex, List<Vector2> used, float targetGap, float maxTargetGap, float minTargetGap,
        float minEchoDistance, out Vector2 position)
    {
        Vector2 cardinal = PlayerControl.ToCardinal(strikeDirection);
        Vector2 perpendicular = new Vector2(-cardinal.y, cardinal.x);

        // Lado do alvo onde o eco fica; ele golpeia de lá para o alvo
        Vector2 preferred = (echoIndex % 3) switch
        {
            0 => perpendicular,
            1 => -perpendicular,
            _ => cardinal
        };

        sides[0] = preferred;
        int count = 1;
        AddSide(perpendicular, preferred, ref count);
        AddSide(-perpendicular, preferred, ref count);
        AddSide(cardinal, preferred, ref count);
        AddSide(-cardinal, preferred, ref count);

        Bounds bounds = hurtbox.bounds;
        Vector2 playerFeet = GetFeet(player, player.transform.position);
        float farthestGap = Mathf.Max(targetGap, maxTargetGap);

        Vector2 best = Vector2.zero;
        float bestDistance = -1f;

        for (int s = 0; s < count; s++)
        {
            Vector2 side = sides[s];
            float extent = Mathf.Abs(side.x) > 0f ? bounds.extents.x : bounds.extents.y;
            Vector2 across = new Vector2(-side.y, side.x);

            foreach (float lateral in laterals)
            {
                Vector2 start = (Vector2)bounds.center + side * extent + across * lateral;

                // Ocupado: afasta em passos até o maxTargetGap
                for (float gap = targetGap; gap <= farthestGap + 0.001f; gap += GapStep)
                {
                    if (TestCandidate(player, playerFeet, start + side * gap, used, minEchoDistance,
                        ref best, ref bestDistance))
                    {
                        position = best;
                        return true;
                    }
                }

                // Depois aproxima em passos até o minTargetGap
                for (float gap = targetGap - GapStep; gap >= minTargetGap - 0.001f; gap -= GapStep)
                {
                    if (TestCandidate(player, playerFeet, start + side * gap, used, minEchoDistance,
                        ref best, ref bestDistance))
                    {
                        position = best;
                        return true;
                    }
                }
            }
        }

        position = best;
        return bestDistance >= 0f;
    }

    // Sem alvo ou sem lugar: dois ao lado e um à frente do player. Começa pelo lugar do eco,
    // depois os outros dois; sem nenhum livre, encurta o preferido antes da parede
    public static Vector3 PlaceAroundPlayer(PlayerControl player, Vector2 strikeDirection, int echoIndex,
        List<Vector2> used, float freeForward, float freeSide, float freeFront, float minEchoDistance)
    {
        Vector3 origin = player.transform.position;
        Vector2 forward = strikeDirection.sqrMagnitude > 0.0001f ? strikeDirection.normalized : Vector2.down;
        Vector2 perpendicular = new Vector2(-forward.y, forward.x);

        int preferred = echoIndex % 3;
        for (int i = 0; i < 3; i++)
        {
            // Índice 0: o preferido; 1 e 2: os outros, na ordem
            int slot = (preferred + i) % 3;
            playerOffsets[i] = slot switch
            {
                0 => forward * freeForward + perpendicular * freeSide,
                1 => forward * freeForward - perpendicular * freeSide,
                _ => forward * freeFront
            };
        }

        Vector2 playerFeet = GetFeet(player, origin);
        Vector2 best = Vector2.zero;
        float bestDistance = -1f;

        foreach (Vector2 offset in playerOffsets)
        {
            if (TestCandidate(player, playerFeet, (Vector2)origin + offset, used, minEchoDistance,
                ref best, ref bestDistance))
            {
                return new Vector3(best.x, best.y, origin.z);
            }
        }

        if (bestDistance >= 0f)
            return new Vector3(best.x, best.y, origin.z);

        // Nenhum livre: o preferido, parando um pouco antes da parede
        Vector2 wanted = playerOffsets[0];
        float length = wanted.magnitude;
        if (length <= 0.0001f) return origin;

        Vector2 direction = wanted / length;
        RaycastHit2D hit = Physics2D.Raycast(playerFeet, direction, length, WallMask);
        if (hit.collider != null)
            length = Mathf.Max(0f, hit.distance - WallMargin);

        return origin + (Vector3)(direction * length);
    }

    // Ao lado e à frente de origin. Com parede no caminho, tenta o outro lado; nos dois, fica em origin
    public static Vector3 PlaceBeside(PlayerControl player, Vector3 origin, Vector2 direction,
        float forwardOffset, float sideOffset, int side)
    {
        Vector2 forward = direction * forwardOffset;
        Vector2 perpendicular = new Vector2(-direction.y, direction.x);

        // Pés do player: a parede é testada no chão
        Vector2 feet = GetFeet(player, origin);
        int wallMask = WallMask;

        for (int attempt = 0; attempt < 2; attempt++)
        {
            Vector2 offset = forward + perpendicular * (side * sideOffset);
            if (!Physics2D.Linecast(feet, feet + offset, wallMask))
                return origin + (Vector3)offset;

            side = -side;
        }

        return origin;
    }

    private static void AddSide(Vector2 side, Vector2 preferred, ref int count)
    {
        if (side != preferred)
            sides[count++] = side;
    }

    // Verdadeiro se o lugar está livre e longe o bastante dos outros ecos.
    // Senão, guarda em best o livre mais afastado deles até agora
    private static bool TestCandidate(PlayerControl player, Vector2 playerFeet, Vector2 candidate,
        List<Vector2> used, float minEchoDistance, ref Vector2 best, ref float bestDistance)
    {
        float distance = DistanceToUsed(candidate, used);
        bool isFarEnough = distance >= minEchoDistance;

        // Só consulta a física se o lugar puder ser aceito ou melhorar o melhor até agora
        if (!isFarEnough && distance <= bestDistance) return false;
        if (!IsFree(player, playerFeet, candidate)) return false;

        best = candidate;
        bestDistance = distance;
        return isFarEnough;
    }

    // Distância até o eco mais próximo deste golpe; sem nenhum, infinita
    private static float DistanceToUsed(Vector2 candidate, List<Vector2> used)
    {
        float nearest = float.PositiveInfinity;
        if (used == null) return nearest;

        foreach (Vector2 position in used)
            nearest = Mathf.Min(nearest, (position - candidate).magnitude);

        return nearest;
    }

    // Livre: o corpo do player, nos pés do ponto, não toca parede nem inimigo,
    // e não há parede entre os pés do player e lá
    private static bool IsFree(PlayerControl player, Vector2 playerFeet, Vector2 position)
    {
        Vector2 feet = GetFeet(player, position);
        int wallMask = WallMask;

        if (Physics2D.Linecast(playerFeet, feet, wallMask)) return false;

        ContactFilter2D filter = ContactFilter2D.noFilter;
        filter.useTriggers = true;
        Physics2D.OverlapBox(feet, player.BodyCollider.bounds.size, 0f, filter, results);

        foreach (Collider2D collider in results)
        {
            if (collider == null || collider.transform.IsChildOf(player.transform)) continue;

            if ((wallMask & (1 << collider.gameObject.layer)) != 0) return false;

            // Trigger sem a tag Hurtbox (como o AttackHitBox do slime) não ocupa lugar
            if (!collider.isTrigger || collider.CompareTag("Hurtbox")) return false;
        }

        return true;
    }

    private static Vector2 GetFeet(PlayerControl player, Vector2 position)
    {
        return position + (Vector2)player.transform.TransformVector(player.BodyCollider.offset);
    }
}
