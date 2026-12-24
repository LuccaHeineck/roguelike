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

    void Awake()
    {
        img = GetComponent<Image>();
        UpdateGradient();
    }

    public void UpdateGradient()
    {
        Texture2D tex = new Texture2D(256, 1);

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

            tex.SetPixel(x, 0, new Color(color.r, color.g, color.b, alpha));
        }

        tex.Apply();

        Sprite sprite = Sprite.Create(tex,
            new Rect(0, 0, 256, 1),
            new Vector2(0.5f, 0.5f));

        img.sprite = sprite;
    }

    // Atualiza em tempo real no Editor ao mudar os valores
    void OnValidate()
    {
        if (img == null)
            img = GetComponent<Image>();
        UpdateGradient();
    }
}