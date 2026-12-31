using UnityEngine;

// Dados de um ataque corpo a corpo. Cada personagem poderá usar o seu
[CreateAssetMenu(fileName = "MeleeAttackData", menuName = "Game/Melee Attack Data")]
public class MeleeAttackData : ScriptableObject
{
    [Header("Lunge")]
    [Tooltip("Quanto o player avança na direção do golpe, em unidades")]
    [SerializeField, Min(0f)] private float lungeDistance = 1f;
    [SerializeField, Min(0.02f)] private float lungeDuration = 0.12f;

    [Header("Timing")]
    [Tooltip("Quando o próximo golpe do combo já pode sair, em segundos")]
    [SerializeField, Min(0f)] private float nextStrikeTime = 0.25f;
    [Tooltip("Quando o player já pode andar ou recomeçar o combo. O dash cancela a qualquer momento")]
    [SerializeField, Min(0f)] private float releaseTime = 0.3f;
    [Tooltip("Duração do golpe inteiro, se o player não fizer mais nada")]
    [SerializeField, Min(0f)] private float duration = 0.54f;
    [Tooltip("Duração do último golpe do combo, que tem uma animação mais longa")]
    [SerializeField, Min(0f)] private float finisherDuration = 0.67f;
    [Tooltip("Por quantos segundos depois de sair do golpe o próximo clique ainda continua o combo")]
    [SerializeField, Min(0f)] private float comboMemory = 0.3f;

    [Header("Sound")]
    [Tooltip("Opcional: som da espada cortando o ar, uma vez por golpe")]
    [SerializeField] private SoundData swingSound;

    public float NextStrikeTime => nextStrikeTime;
    public float ReleaseTime => releaseTime;
    public float Duration => duration;
    public float FinisherDuration => finisherDuration;
    public float ComboMemory => comboMemory;
    public SoundData SwingSound => swingSound;

    // Começa rápido e freia até parar. A área embaixo dessa curva é a lungeDistance
    public float GetLungeSpeed(float time)
    {
        float remaining = 1f - Mathf.Clamp01(time / lungeDuration);
        return 2f * lungeDistance / lungeDuration * remaining;
    }
}
