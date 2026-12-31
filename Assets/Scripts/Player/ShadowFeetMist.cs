using UnityEngine;

// Névoa nos pés da sombra, num objeto filho dela. Cresce no aviso de fim
public class ShadowFeetMist : MistSprite
{
    [Tooltip("Raio da névoa dos pés")]
    [SerializeField, Min(0f)] private float radius = 1.6f;

    private float mistTime;

    public void Show(int sortingLayerID, int sortingOrder)
    {
        SpriteRenderer.sortingLayerID = sortingLayerID;
        SpriteRenderer.sortingOrder = sortingOrder;

        Setup(MistShape.Feet, radius);
        mistTime = 0f;
        SetFloat(MistTimeId, mistTime);
        SetPower(0f);
    }

    // 0 = parada, 1 = no fim do aviso
    public void SetPower(float power)
    {
        SetFloat(PowerId, Mathf.Clamp01(power));
    }

    // Time.deltaTime: com o jogo pausado, a névoa também para
    private void Update()
    {
        mistTime += Time.deltaTime;
        SetFloat(MistTimeId, mistTime);
    }
}
