using System;
using UnityEngine;

// Sombra parada que fica onde o player estava ao usar a Troca das Sombras
[RequireComponent(typeof(SpriteRenderer))]
public class ShadowClone : MonoBehaviour
{
    [Header("Sprites parados")]
    [SerializeField] private Sprite idleDown;
    [SerializeField] private Sprite idleUp;
    [SerializeField] private Sprite idleLeft;
    [SerializeField] private Sprite idleRight;

    [Tooltip("Segundos para sumir depois do tempo de vida")]
    [SerializeField, Min(0f)] private float fadeDuration = 0.2f;

    [Tooltip("Opcional: névoa nos pés, num objeto filho")]
    [SerializeField] private ShadowFeetMist feetMist;

    [Header("Aviso de fim")]
    [Tooltip("Segundos antes do fim do tempo de vida em que a sombra começa a piscar. 0 = sem aviso")]
    [SerializeField, Min(0f)] private float warningDuration = 1f;
    [Tooltip("Alpha no ponto mais apagado da piscada")]
    [SerializeField, Range(0f, 1f)] private float warningMinAlpha = 0.3f;
    [Tooltip("Piscadas por segundo no começo do aviso")]
    [SerializeField, Min(0f)] private float warningStartSpeed = 3f;
    [Tooltip("Piscadas por segundo no fim do aviso")]
    [SerializeField, Min(0f)] private float warningEndSpeed = 10f;

    private SpriteRenderer spriteRenderer;
    private Color baseColor;
    private float lifetime;
    private float timer;
    private float blinkPhase;
    private float currentAlpha = 1f;
    private float fadeStartAlpha = 1f;
    private bool hasEnded;
    private Health ownerHealth;

    // Só quando o tempo de vida acaba sozinho, antes do Ended. Nunca na troca, no Dismiss ou no OnDestroy
    public event Action Expired;

    // Uma vez só: no começo do fade, na troca ou, se for destruída antes, no OnDestroy
    public event Action Ended;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
    }

    public void Show(PlayerControl player, Vector2 facing, float lifetime)
    {
        transform.position = player.transform.position;
        transform.localScale = player.transform.lossyScale;

        spriteRenderer.sortingLayerID = player.SpriteRenderer.sortingLayerID;
        spriteRenderer.sortingOrder = player.SpriteRenderer.sortingOrder - 1;

        if (feetMist != null)
            feetMist.Show(spriteRenderer.sortingLayerID, spriteRenderer.sortingOrder - 1);

        // Sempre o sprite parado: o atual pode trazer o corte da espada junto
        spriteRenderer.sprite = PickSprite(facing);

        this.lifetime = lifetime;
        timer = 0f;
        blinkPhase = 0f;
        SetAlpha(1f);

        // Some se o player morrer, inclusive durante o fade
        ownerHealth = player.Health;
        if (ownerHealth != null)
            ownerHealth.OnDeath += Dismiss;
    }

    // Na troca: vai para onde o player estava e começa a sumir na hora
    public void SwapTo(Vector3 position, Vector2 facing)
    {
        transform.position = position;
        spriteRenderer.sprite = PickSprite(facing);

        lifetime = timer;
        End();
    }

    // Time.deltaTime: com o jogo pausado, a sombra também para
    private void Update()
    {
        timer += Time.deltaTime;
        if (timer < lifetime)
        {
            UpdateWarning();
            return;
        }

        if (!hasEnded)
            Expired?.Invoke();

        End();

        float fadeTime = timer - lifetime;
        if (fadeDuration <= 0f || fadeTime >= fadeDuration)
        {
            Destroy(gameObject);
            return;
        }

        // Apaga a partir do alpha em que estava, sem voltar para 1
        SetAlpha(fadeStartAlpha * (1f - fadeTime / fadeDuration));
    }

    // Pisca cada vez mais rápido perto do fim. A fase é somada, e não timer * velocidade,
    // para a piscada não dar saltos enquanto a velocidade muda
    private void UpdateWarning()
    {
        float remaining = lifetime - timer;
        if (warningDuration <= 0f || remaining > warningDuration) return;

        float progress = 1f - remaining / warningDuration;
        if (feetMist != null)
            feetMist.SetPower(progress);

        float speed = Mathf.Lerp(warningStartSpeed, warningEndSpeed, progress);
        blinkPhase += speed * Time.deltaTime;

        // Começa em 0: totalmente visível
        float blink = 0.5f - 0.5f * Mathf.Cos(2f * Mathf.PI * blinkPhase);
        SetAlpha(Mathf.Lerp(1f, warningMinAlpha, blink));
    }

    // Na troca de sala ela é descarregada junto com a cena e cai aqui
    private void OnDestroy()
    {
        if (ownerHealth != null)
            ownerHealth.OnDeath -= Dismiss;

        End();
    }

    // Some na hora, sem fade: na morte o tempo do jogo está parado.
    // Sem End() aqui: na troca de skill, a recarga cairia na habilidade nova
    public void Dismiss()
    {
        enabled = false; // o Update não roda mais, então não explode
        Destroy(gameObject);
    }

    private void End()
    {
        if (hasEnded) return;

        hasEnded = true;

        // O fade começa aqui (no fim natural e na troca), a partir do alpha atual
        fadeStartAlpha = currentAlpha;
        Ended?.Invoke();
    }

    private Sprite PickSprite(Vector2 facing)
    {
        if (facing.x > 0f) return idleRight;
        if (facing.x < 0f) return idleLeft;
        if (facing.y > 0f) return idleUp;
        return idleDown;
    }

    // Pela cor, e não pelo material: renderer.material criaria uma cópia
    private void SetAlpha(float alpha)
    {
        currentAlpha = alpha;

        Color color = baseColor;
        color.a = baseColor.a * alpha;
        spriteRenderer.color = color;

        if (feetMist != null)
            feetMist.SetAlpha(alpha);
    }
}
