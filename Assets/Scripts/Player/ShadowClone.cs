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

    private SpriteRenderer spriteRenderer;
    private Color baseColor;
    private float lifetime;
    private float timer;
    private bool hasEnded;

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

        // Sempre o sprite parado: o atual pode trazer o corte da espada junto
        spriteRenderer.sprite = PickSprite(facing);

        this.lifetime = lifetime;
        timer = 0f;
        SetAlpha(1f);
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
        if (timer < lifetime) return;

        End();

        float fadeTime = timer - lifetime;
        if (fadeDuration <= 0f || fadeTime >= fadeDuration)
        {
            Destroy(gameObject);
            return;
        }

        SetAlpha(1f - fadeTime / fadeDuration);
    }

    // Na troca de sala ela é descarregada junto com a cena e cai aqui
    private void OnDestroy()
    {
        End();
    }

    // Some na hora, sem fade: na morte o tempo do jogo está parado
    public void Dismiss()
    {
        Destroy(gameObject);
    }

    private void End()
    {
        if (hasEnded) return;

        hasEnded = true;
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
        Color color = baseColor;
        color.a = baseColor.a * alpha;
        spriteRenderer.color = color;
    }
}
