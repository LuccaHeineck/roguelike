using System.Collections.Generic;
using UnityEngine;

// Sombra que repete um golpe de espada do player. Fere com golpe de sombra:
// sem empurrar, sem interromper e sem ativar itens
[RequireComponent(typeof(SpriteRenderer), typeof(Animator))]
public class ShadowStrike : MonoBehaviour
{
    // Folga antes da parede, para os pés não entrarem nela
    private const float WallSkin = 0.05f;

    [Tooltip("Área do golpe, num objeto filho. Copia a do player quando ela também é um PolygonCollider2D")]
    [SerializeField] private PolygonCollider2D hitbox;
    [Tooltip("Gira para a direção do golpe, como o attackPivot do player")]
    [SerializeField] private Transform hitboxPivot;
    [Tooltip("Segundos finais em que a sombra some aos poucos")]
    [SerializeField, Min(0f)] private float fadeDuration = 0.2f;

    [Header("Névoa")]
    [Tooltip("Opcional: névoa nos pés, num objeto filho")]
    [SerializeField] private ShadowFeetMist feetMist;
    [Tooltip("Opcional: névoa saindo de trás da capa, num objeto filho")]
    [SerializeField] private ShadowCapeMist capeMist;

    [Header("Som")]
    [Tooltip("Opcional: som do golpe da sombra")]
    [SerializeField] private SoundData swingSound;

    private readonly HashSet<Health> hitHealths = new HashSet<Health>();
    private readonly List<Collider2D> overlapResults = new List<Collider2D>();
    private readonly List<RaycastHit2D> castResults = new List<RaycastHit2D>();

    private SpriteRenderer spriteRenderer;
    private Animator animator;
    private Color baseColor;

    private DamageSource source;
    private Health ownerHealth;
    private MeleeAttackData attackData;
    private Vector2 direction;
    private Vector2 groundOffset;
    private int damage;
    private float duration;
    private float timer;
    private int wallMask;
    private bool stopAtEnemies;
    private Vector2 bodySize;
    private bool isShown;
    private bool isDismissed;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        baseColor = spriteRenderer.color;

        if (hitbox != null)
            hitbox.enabled = false;
    }

    // maxDuration > 0 encurta a sombra, com o fade no fim.
    // stopAtEnemies: o avanço para antes de entrar no corpo de um inimigo
    public void Show(PlayerControl player, StrikeInfo strike, int damage, float maxDuration = 0f,
        bool stopAtEnemies = false)
    {
        this.damage = damage;
        this.stopAtEnemies = stopAtEnemies;
        attackData = strike.AttackData;
        direction = strike.Direction;
        bodySize = player.BodyCollider.bounds.size;

        // Só o último golpe do combo usa a animação longa
        duration = 0f;
        if (attackData != null)
            duration = strike.IsFinisher ? attackData.FinisherDuration : attackData.Duration;
        if (maxDuration > 0f)
            duration = Mathf.Min(duration, maxDuration);

        timer = 0f;
        wallMask = LayerMask.GetMask("Walls");
        source = player.GetComponent<DamageSource>();
        groundOffset = player.transform.TransformVector(player.BodyCollider.offset);

        transform.position = strike.Position;
        transform.localScale = player.transform.lossyScale;

        // Sempre atrás do player, mesmo com a sombra na frente: a névoa nunca cobre personagens
        int mistLayer = player.SpriteRenderer.sortingLayerID;
        int mistOrder = player.SpriteRenderer.sortingOrder - 2;
        if (feetMist != null)
            feetMist.Show(mistLayer, mistOrder);
        if (capeMist != null)
            capeMist.Show(mistLayer, mistOrder, strike.Cardinal);

        spriteRenderer.sortingLayerID = player.SpriteRenderer.sortingLayerID;
        // Mais para baixo que o player, fica na frente dele; senão, atrás
        int sortingOffset = strike.Position.y < player.transform.position.y ? 1 : -1;
        spriteRenderer.sortingOrder = player.SpriteRenderer.sortingOrder + sortingOffset;
        spriteRenderer.flipX = strike.FlipX;
        SetAlpha(1f);

        SetupHitbox(player, strike.Cardinal);

        // Play direto no estado do golpe, sem o trigger Attacking
        animator.SetFloat("lastInputX", strike.Cardinal.x);
        animator.SetFloat("lastInputY", strike.Cardinal.y);
        animator.SetInteger("ComboStep", strike.ComboStep);
        animator.Play($"Attack{strike.ComboStep + 1} Blend Tree", 0, 0f);

        // Na morte do player, some na hora e não fere mais
        ownerHealth = player.Health;
        if (ownerHealth != null)
            ownerHealth.OnDeath += Dismiss;

        isShown = true;
        AudioManager.TryPlay(swingSound);
    }

    // Time.deltaTime: com o jogo pausado, a sombra também para
    private void Update()
    {
        if (!isShown || isDismissed) return;

        float deltaTime = Time.deltaTime;
        if (deltaTime <= 0f) return;

        timer += deltaTime;
        Lunge(deltaTime);

        if (hitbox != null && hitbox.enabled)
            CheckHits();

        if (timer >= duration)
        {
            Destroy(gameObject);
            return;
        }

        float fadeStart = duration - fadeDuration;
        if (fadeDuration > 0f && timer > fadeStart)
            SetAlpha(1f - (timer - fadeStart) / fadeDuration);
    }

    // Chamados pela animação do golpe
    private void EnableHitbox()
    {
        if (!isShown || isDismissed || hitbox == null) return;

        hitbox.enabled = true;
        CheckHits();
    }

    private void DisableHitbox()
    {
        if (hitbox != null)
            hitbox.enabled = false;
    }

    // Algumas animações de ataque ainda chamam este nome
    private void DisableAll() => DisableHitbox();

    private void OnDestroy()
    {
        if (ownerHealth != null)
            ownerHealth.OnDeath -= Dismiss;
    }

    private void Dismiss()
    {
        isDismissed = true;
        DisableHitbox();
        Destroy(gameObject);
    }

    // Mesmo avanço do golpe do player, parando um pouco antes da parede
    private void Lunge(float deltaTime)
    {
        if (attackData == null) return;

        float step = attackData.GetLungeSpeed(timer) * deltaTime;
        if (step <= 0f) return;

        Vector2 feet = (Vector2)transform.position + groundOffset;
        RaycastHit2D wallHit = Physics2D.Raycast(feet, direction, step + WallSkin, wallMask);
        if (wallHit.collider != null)
            step = Mathf.Max(0f, wallHit.distance - WallSkin);

        if (stopAtEnemies)
            step = LimitByEnemies(feet, step);

        transform.position += (Vector3)(direction * step);
    }

    // A caixa do corpo, nos pés, não entra no corpo (collider sólido) de um inimigo
    private float LimitByEnemies(Vector2 feet, float step)
    {
        if (step <= 0f) return step;

        ContactFilter2D filter = ContactFilter2D.noFilter;
        filter.useTriggers = false;
        int count = Physics2D.BoxCast(feet, bodySize, 0f, direction, filter, castResults, step + WallSkin);

        for (int i = 0; i < count; i++)
        {
            Collider2D collider = castResults[i].collider;
            if (collider == null) continue;

            Health health = collider.GetComponentInParent<Health>();
            if (health == null || health == ownerHealth) continue;

            step = Mathf.Min(step, Mathf.Max(0f, castResults[i].distance - WallSkin));
        }

        return step;
    }

    private void SetupHitbox(PlayerControl player, Vector2 cardinal)
    {
        if (hitboxPivot != null)
        {
            float angle = Mathf.Atan2(cardinal.y, cardinal.x) * Mathf.Rad2Deg;
            hitboxPivot.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        if (hitbox == null) return;

        // Mesma forma da hitbox do player; se ela não for um polígono, fica a do prefab
        PlayerAttackHitboxController controller = player.GetComponent<PlayerAttackHitboxController>();
        if (controller != null && controller.Hitbox is PolygonCollider2D playerHitbox)
        {
            hitbox.offset = playerHitbox.offset;
            hitbox.pathCount = playerHitbox.pathCount;
            for (int i = 0; i < playerHitbox.pathCount; i++)
                hitbox.SetPath(i, playerHitbox.GetPath(i));
        }

        hitbox.enabled = false;
    }

    // Overlap a cada frame, sem Rigidbody: o SyncTransforms põe a física na posição atual
    private void CheckHits()
    {
        if (source == null) return;

        Physics2D.SyncTransforms();

        // Sem filtro de layer: a hurtbox do slime fica na layer Enemies
        ContactFilter2D filter = ContactFilter2D.noFilter;
        filter.useTriggers = true;
        hitbox.Overlap(filter, overlapResults);

        Vector2 position = transform.position;
        Vector2 feet = position + groundOffset;

        // Copia: um acerto que mata pode mexer na física no meio do laço
        Collider2D[] colliders = overlapResults.ToArray();
        foreach (Collider2D collider in colliders)
        {
            // Um acerto anterior pode ter destruído este inimigo
            if (collider == null || !collider.CompareTag("Hurtbox")) continue;

            Health health = collider.GetComponentInParent<Health>();
            if (health == null || health == ownerHealth || hitHealths.Contains(health)) continue;

            // Atrás da parede não conta como atingido
            if (AreaDamage.IsBehindWall(feet, health)) continue;

            hitHealths.Add(health);

            Vector2 hitDirection = ((Vector2)health.transform.position - position).normalized;
            if (hitDirection == Vector2.zero)
                hitDirection = direction;

            source.TryShadowHit(collider, hitDirection, collider.ClosestPoint(position), damage);

            if (source == null || isDismissed) return;
        }
    }

    // Pela cor, e não pelo material: renderer.material criaria uma cópia
    private void SetAlpha(float alpha)
    {
        Color color = baseColor;
        alpha = Mathf.Clamp01(alpha);
        color.a = baseColor.a * alpha;
        spriteRenderer.color = color;

        if (feetMist != null)
            feetMist.SetAlpha(alpha);
        if (capeMist != null)
            capeMist.SetAlpha(alpha);
    }
}
