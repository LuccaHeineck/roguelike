using UnityEngine;

// Névoa da troca e da explosão: o shader abre e desfaz a névoa conforme o _Progress
public class ShadowMist : MistSprite
{
    [Tooltip("Segundos da névoa da troca")]
    [SerializeField, Min(0f)] private float swapDuration = 0.5f;
    [Tooltip("Segundos da névoa da explosão")]
    [SerializeField, Min(0f)] private float explosionDuration = 0.65f;

    [Header("Som")]
    [Tooltip("Opcional: som da névoa da troca")]
    [SerializeField] private SoundData swapSound;
    [Tooltip("Opcional: som da explosão da sombra")]
    [SerializeField] private SoundData explosionSound;

    private float duration;
    private float timer;

    public void Show(Vector3 position, float radius, MistShape shape)
    {
        transform.position = position;
        Setup(shape, radius);

        duration = shape == MistShape.Explosion ? explosionDuration : swapDuration;
        timer = 0f;
        SetFloat(ProgressId, 0f);

        AudioManager.TryPlay(shape == MistShape.Explosion ? explosionSound : swapSound);
    }

    // Tempo sem escala: na tela de morte o jogo para, e a névoa não pode ficar congelada
    private void Update()
    {
        timer += Time.unscaledDeltaTime;

        if (duration <= 0f || timer >= duration)
        {
            Destroy(gameObject);
            return;
        }

        SetFloat(ProgressId, timer / duration);
    }
}
