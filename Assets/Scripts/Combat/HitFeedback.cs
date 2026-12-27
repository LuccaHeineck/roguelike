using UnityEngine;

// O que o jogo faz para o acerto ter peso. Vai em quem apanha
[RequireComponent(typeof(Health))]
public class HitFeedback : MonoBehaviour
{
    [Header("Congelamento (segundos)")]
    [SerializeField] private float hitFreeze = 0.05f;
    [SerializeField] private float deathFreeze = 0.08f;

    private Health health;

    private void Awake() => health = GetComponent<Health>();

    private void OnEnable() => health.OnHit += HandleHit;

    private void OnDisable() => health.OnHit -= HandleHit;

    private void HandleHit(HitInfo hit)
    {
        GameManager.Instance.FreezeFrame(health.IsDead ? deathFreeze : hitFreeze);
    }
}