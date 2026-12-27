using UnityEngine;
using UnityEngine.UI;

public class HoverGradient : MonoBehaviour
{
    [Header("Gradient settings")]
    [Range(0.1f, 5f)]
    public float falloff = 1f;    // quanto maior, mais concentrado no centro

    [Range(0f, 1f)]
    public float intensity = 1f;   // alpha máximo no centro

    [Range(0f, 1f)]
    public float width = 1f;       // quanto do botão o gradiente ocupa

    public Color color = Color.white;  // cor do gradiente

    private Image img;

    // Criados uma vez e reaproveitados a cada atualização
    private Texture2D texture;
    private Sprite sprite;

    void Awake()
    {
        img = GetComponent<Image>();
        UpdateGradient();
    }

    public void UpdateGradient()
    {
        if (img == null)
            return;

        if (texture == null)
        {
            texture = new Texture2D(256, 1);
            texture.hideFlags = HideFlags.HideAndDontSave; // a Unity não salva a textura na cena
        }

        for (int x = 0; x < 256; x++)
        {
            float t = x / 255f;

            // Centraliza e aplica a largura
            float center = (t - 0.5f) / width + 0.5f;
            center = Mathf.Clamp01(center);

            // Aplica a velocidade na curva do seno
            float alpha = Mathf.Pow(
                Mathf.Sin(center * Mathf.PI),
                falloff  // quanto maior, mais rápido cai nas bordas
            ) * intensity;

            texture.SetPixel(x, 0, new Color(color.r, color.g, color.b, alpha));
        }

        texture.Apply();

        if (sprite == null)
        {
            sprite = Sprite.Create(texture,
                new Rect(0, 0, 256, 1),
                new Vector2(0.5f, 0.5f));
            sprite.hideFlags = HideFlags.HideAndDontSave; // a Unity não salva o sprite na cena
        }

        img.sprite = sprite;
    }

    // Atualiza em tempo real no Editor ao mudar os valores
    void OnValidate()
    {
        if (img == null)
            img = GetComponent<Image>();
        UpdateGradient();
    }

    // Com HideAndDontSave eles não somem sozinhos na troca de cena
    void OnDestroy()
    {
        DestroyGenerated(sprite);
        DestroyGenerated(texture);
    }

    private static void DestroyGenerated(Object generated)
    {
        if (generated == null)
            return;

        if (Application.isPlaying)
            Destroy(generated);
        else
            DestroyImmediate(generated);
    }
}