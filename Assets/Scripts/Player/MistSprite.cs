using UnityEngine;

// Formas da névoa no shader Custom/ShadowMist
public enum MistShape
{
    Swap = 0,
    Explosion = 1,
    Feet = 2,
    Cape = 3
}

// Base das névoas da Troca das Sombras: tamanho, valores do shader e alpha
[RequireComponent(typeof(SpriteRenderer))]
public abstract class MistSprite : MonoBehaviour
{
    protected static readonly int ShapeId = Shader.PropertyToID("_Shape");
    protected static readonly int RadiusId = Shader.PropertyToID("_Radius");
    protected static readonly int SeedId = Shader.PropertyToID("_Seed");
    protected static readonly int ProgressId = Shader.PropertyToID("_Progress");
    protected static readonly int PowerId = Shader.PropertyToID("_Power");
    protected static readonly int MistTimeId = Shader.PropertyToID("_MistTime");
    protected static readonly int BackXId = Shader.PropertyToID("_BackX");
    protected static readonly int BackYId = Shader.PropertyToID("_BackY");

    private SpriteRenderer spriteRenderer;
    private MaterialPropertyBlock propertyBlock;
    private Color baseColor;
    private float mistTime;

    // Criado na primeira vez: um filho desativado no prefab ainda não rodou o Awake
    protected SpriteRenderer SpriteRenderer
    {
        get
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
                baseColor = spriteRenderer.color;
                propertyBlock = new MaterialPropertyBlock();
            }

            return spriteRenderer;
        }
    }

    // Escala o sprite para o diâmetro da área e manda a forma, o raio e uma semente nova
    protected void Setup(MistShape shape, float radius)
    {
        Sprite sprite = SpriteRenderer.sprite;
        if (sprite != null)
        {
            Vector2 size = sprite.bounds.size;
            float diameter = radius * 2f;

            // Num filho, desconta a escala do pai para o tamanho no mundo ficar certo
            Vector3 parentScale = transform.parent != null ? transform.parent.lossyScale : Vector3.one;
            transform.localScale = new Vector3(
                size.x > 0f && parentScale.x != 0f ? diameter / size.x / parentScale.x : 1f,
                size.y > 0f && parentScale.y != 0f ? diameter / size.y / parentScale.y : 1f,
                1f);
        }

        SetFloat(ShapeId, (float)shape);
        SetFloat(RadiusId, radius);
        SetFloat(SeedId, Random.value);
    }

    // Pelo MaterialPropertyBlock, e não pelo renderer.material, que criaria uma cópia
    protected void SetFloat(int id, float value)
    {
        SpriteRenderer renderer = SpriteRenderer;
        renderer.GetPropertyBlock(propertyBlock);
        propertyBlock.SetFloat(id, value);
        renderer.SetPropertyBlock(propertyBlock);
    }

    // Tempo do movimento da névoa, para as que ficam paradas nos personagens
    protected void ResetMistTime()
    {
        mistTime = 0f;
        SetFloat(MistTimeId, mistTime);
    }

    protected void AdvanceMistTime(float deltaTime)
    {
        mistTime += deltaTime;
        SetFloat(MistTimeId, mistTime);
    }

    public void SetAlpha(float alpha)
    {
        SpriteRenderer renderer = SpriteRenderer;
        Color color = baseColor;
        color.a = baseColor.a * alpha;
        renderer.color = color;
    }
}
