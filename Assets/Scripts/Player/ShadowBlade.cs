using System.Collections.Generic;
using UnityEngine;

// Corte da Lâmina de Sombra: voa reto, atravessa inimigos e some na parede ou no alcance.
// Sem Rigidbody nem collider: cada passo é testado com casts, para não pular inimigos com fps baixo
[RequireComponent(typeof(SpriteRenderer))]
public class ShadowBlade : MonoBehaviour
{
    private enum Phase { Spawn, Flight, End }

    [Tooltip("Quadros do surgimento, tocados uma vez no começo do voo")]
    [SerializeField] private Sprite[] spawnFrames;
    [Tooltip("Quadros do voo, repetidos até a Lâmina parar")]
    [SerializeField] private Sprite[] flightFrames;
    [Tooltip("Quadros do fim, tocados uma vez parada no lugar antes de sumir")]
    [SerializeField] private Sprite[] endFrames;
    [Tooltip("Segundos de cada quadro")]
    [SerializeField, Min(0.01f)] private float frameDuration = 0.06f;

    [Header("Som")]
    [Tooltip("Opcional: som do lançamento da Lâmina")]
    [SerializeField] private SoundData launchSound;

    private readonly HashSet<Health> hitHealths = new HashSet<Health>();

    private SpriteRenderer spriteRenderer;
    private Phase phase;
    private int frameIndex;
    private float frameTimer;

    private DamageSource source;
    private Health ownerHealth;
    private Vector2 groundOffset;
    private Vector2 direction;
    private int damage;
    private float speed;
    private float remainingRange;
    private Vector2 size;
    private float angle;
    private int wallMask;

    // size.x = espessura na direção do voo, size.y = largura
    public void Launch(DamageSource source, Vector2 origin, Vector2 groundOffset, Vector2 direction,
        int damage, float speed, float range, Vector2 size)
    {
        this.source = source;
        this.groundOffset = groundOffset;
        this.direction = direction.normalized;
        this.damage = damage;
        this.speed = speed;
        this.size = size;
        remainingRange = range;
        wallMask = LayerMask.GetMask("Walls");
        ownerHealth = source != null ? source.Owner.GetComponentInParent<Health>() : null;
        AudioManager.TryPlay(launchSound);

        transform.position = new Vector3(origin.x, origin.y, transform.position.z);
        // Gira só em Z: o transform.right, para a esquerda, pode girar em Y e espelhar o desenho
        angle = Mathf.Atan2(this.direction.y, this.direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        spriteRenderer = GetComponent<SpriteRenderer>();
        frameTimer = 0f;
        StartPhase(HasFrames(spawnFrames) ? Phase.Spawn : Phase.Flight);
    }

    private void Update()
    {
        // O fim não depende do source: só termina a animação e some
        if (phase == Phase.End)
        {
            Animate(Time.deltaTime);
            return;
        }

        if (source == null)
        {
            Destroy(gameObject);
            return;
        }

        // Pausado (timeScale 0): a Lâmina fica parada
        float deltaTime = Time.deltaTime;
        if (deltaTime <= 0f) return;

        Animate(deltaTime);

        float step = Mathf.Min(speed * deltaTime, remainingRange);
        Vector2 position = transform.position;
        Vector2 groundPoint = position + groundOffset;

        // Parede primeiro, pelo centro no chão: o passo para nela
        RaycastHit2D wallHit = Physics2D.Raycast(groundPoint, direction, step, wallMask);
        bool hitWall = wallHit.collider != null;
        if (hitWall)
            step = wallHit.distance;

        // Também com passo zero: o cast pega quem já está encostado na Lâmina
        HitEnemies(position, groundPoint, step);

        transform.position += (Vector3)(direction * step);
        remainingRange -= step;

        // Para no lugar e não fere mais ninguém
        if (hitWall || remainingRange <= 0f)
            StartPhase(Phase.End);
    }

    private void HitEnemies(Vector2 position, Vector2 groundPoint, float step)
    {
        // Sem filtro de layer: a hurtbox do slime fica na layer Enemies
        RaycastHit2D[] hits = Physics2D.BoxCastAll(position, size, angle, direction, step);
        foreach (RaycastHit2D hit in hits)
        {
            // Um acerto anterior pode ter matado e destruído este inimigo
            Collider2D collider = hit.collider;
            if (collider == null || !collider.CompareTag("Hurtbox")) continue;

            Health health = collider.GetComponentInParent<Health>();
            if (health == null || health == ownerHealth || hitHealths.Contains(health)) continue;

            // Atrás da parede não conta como atingido: no próximo passo ele pode aparecer
            if (AreaDamage.IsBehindWall(groundPoint, health)) continue;

            // Cada Health leva o golpe uma vez só por Lâmina
            hitHealths.Add(health);
            source.TryHit(collider, direction, collider.ClosestPoint(position), damage);

            // O acerto pode ter destruído o dono do golpe
            if (source == null) return;
        }
    }

    // Avança os quadros pelo tempo; com fps baixo, pula mais de um quadro no mesmo frame
    private void Animate(float deltaTime)
    {
        if (deltaTime <= 0f) return;

        frameTimer += deltaTime;
        while (frameTimer >= frameDuration)
        {
            frameTimer -= frameDuration;
            if (!NextFrame()) return;
        }
    }

    // Falso quando a Lâmina foi destruída
    private bool NextFrame()
    {
        frameIndex++;

        switch (phase)
        {
            case Phase.Spawn:
                if (frameIndex < spawnFrames.Length)
                    ShowFrame(spawnFrames);
                else
                    StartPhase(Phase.Flight);
                return true;

            case Phase.Flight:
                if (HasFrames(flightFrames))
                {
                    frameIndex %= flightFrames.Length;
                    ShowFrame(flightFrames);
                }
                return true;

            default:
                if (frameIndex < endFrames.Length)
                {
                    ShowFrame(endFrames);
                    return true;
                }

                Destroy(gameObject);
                return false;
        }
    }

    private void StartPhase(Phase newPhase)
    {
        phase = newPhase;
        frameIndex = 0;

        if (phase == Phase.Spawn)
        {
            ShowFrame(spawnFrames);
        }
        else if (phase == Phase.Flight)
        {
            // Sem quadros de voo, mantém o sprite atual
            if (HasFrames(flightFrames))
                ShowFrame(flightFrames);
        }
        else
        {
            // O fim conta o próprio tempo desde o primeiro quadro
            frameTimer = 0f;

            if (HasFrames(endFrames))
                ShowFrame(endFrames);
            else
                Destroy(gameObject);
        }
    }

    private void ShowFrame(Sprite[] frames)
    {
        spriteRenderer.sprite = frames[frameIndex];
    }

    private static bool HasFrames(Sprite[] frames)
    {
        return frames != null && frames.Length > 0;
    }
}
