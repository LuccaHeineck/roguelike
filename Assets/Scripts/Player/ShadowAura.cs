using UnityEngine;

// Névoa escura atrás do player enquanto a Todos que já Fui está ativa. Usa a forma da capa da sombra
public class ShadowAura : MistSprite
{
    [Tooltip("Raio da névoa")]
    [SerializeField, Min(0f)] private float radius = 1.6f;
    [Tooltip("Deslocamento em relação à posição do player")]
    [SerializeField] private Vector2 offset = new Vector2(0f, -0.1f);

    public void Show(int sortingLayerID, int sortingOrder, Vector2 facing)
    {
        SpriteRenderer.sortingLayerID = sortingLayerID;
        SpriteRenderer.sortingOrder = sortingOrder;

        Setup(MistShape.Cape, radius);
        SetDirection(facing);
        ResetMistTime();
    }

    // Na posição do player, mais o offset, mantendo o Z da névoa
    public void SetPosition(Vector3 playerPosition)
    {
        transform.position = new Vector3(playerPosition.x + offset.x, playerPosition.y + offset.y,
            transform.position.z);
    }

    // Sai pelas costas: o contrário da direção. Não reinicia o tempo da névoa
    public void SetDirection(Vector2 facing)
    {
        Vector2 back = -facing.normalized;
        SetFloat(BackXId, back.x);
        SetFloat(BackYId, back.y);
    }

    // Time.deltaTime: com o jogo pausado, a névoa também para
    private void Update()
    {
        AdvanceMistTime(Time.deltaTime);
    }
}
