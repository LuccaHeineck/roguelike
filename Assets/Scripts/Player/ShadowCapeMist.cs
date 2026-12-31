using UnityEngine;

// Névoa que sai de trás da capa da sombra, num objeto filho dela
public class ShadowCapeMist : MistSprite
{
    [Tooltip("Raio da névoa da capa")]
    [SerializeField, Min(0f)] private float radius = 1.6f;

    public void Show(int sortingLayerID, int sortingOrder, Vector2 strikeDirection)
    {
        SpriteRenderer.sortingLayerID = sortingLayerID;
        SpriteRenderer.sortingOrder = sortingOrder;

        Setup(MistShape.Cape, radius);

        // Sai pelas costas: o contrário do golpe
        Vector2 back = -strikeDirection.normalized;
        SetFloat(BackXId, back.x);
        SetFloat(BackYId, back.y);

        ResetMistTime();
    }

    // Time.deltaTime: com o jogo pausado, a névoa também para
    private void Update()
    {
        AdvanceMistTime(Time.deltaTime);
    }
}
