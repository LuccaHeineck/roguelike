using UnityEngine;

// Dados de um ataque corpo a corpo. Cada personagem poderá usar o seu
[CreateAssetMenu(fileName = "MeleeAttackData", menuName = "Game/Melee Attack Data")]
public class MeleeAttackData : ScriptableObject
{
    [Header("Lunge")]
    [Tooltip("Quanto o player avança na direção do golpe, em unidades")]
    [SerializeField, Min(0f)] private float lungeDistance = 1f;
    [SerializeField, Min(0.02f)] private float lungeDuration = 0.12f;

    // Começa rápido e freia até parar. A área embaixo dessa curva é a lungeDistance
    public float GetLungeSpeed(float time)
    {
        float remaining = 1f - Mathf.Clamp01(time / lungeDuration);
        return 2f * lungeDistance / lungeDuration * remaining;
    }
}
