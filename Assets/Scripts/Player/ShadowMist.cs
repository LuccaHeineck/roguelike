using UnityEngine;

// Névoa provisória da Troca das Sombras: um círculo do tamanho da área, que some aos poucos
[RequireComponent(typeof(SpriteRenderer))]
public class ShadowMist : MonoBehaviour
{
    [Tooltip("Segundos para sumir")]
    [SerializeField, Min(0f)] private float fadeDuration = 0.25f;

    private SpriteRenderer spriteRenderer;
    private Color baseColor;
    private float timer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseColor = spriteRenderer.color;
    }

    public void Show(Vector3 position, float radius)
    {
        transform.position = position;

        // Escala para o círculo ter exatamente o diâmetro da área
        if (spriteRenderer.sprite != null)
        {
            Vector2 size = spriteRenderer.sprite.bounds.size;
            float diameter = radius * 2f;
            transform.localScale = new Vector3(
                size.x > 0f ? diameter / size.x : 1f,
                size.y > 0f ? diameter / size.y : 1f,
                1f);
        }

        timer = 0f;
    }

    // Tempo sem escala: na tela de morte o jogo para, e a névoa não pode ficar congelada
    private void Update()
    {
        timer += Time.unscaledDeltaTime;

        if (fadeDuration <= 0f || timer >= fadeDuration)
        {
            Destroy(gameObject);
            return;
        }

        Color color = baseColor;
        color.a = baseColor.a * (1f - timer / fadeDuration);
        spriteRenderer.color = color;
    }
}
