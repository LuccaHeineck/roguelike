using Cinemachine;
using UnityEngine;

// O que o jogo faz para o acerto ter peso. Vai em quem apanha
[RequireComponent(typeof(Health), typeof(CinemachineImpulseSource))]
public class HitFeedback : MonoBehaviour
{
    [Header("Congelamento (segundos)")]
    [SerializeField] private float hitFreeze = 0.05f;
    [SerializeField] private float deathFreeze = 0.08f;

    [Header("Tremor (força)")]
    [SerializeField] private float hitShake = 0.08f;
    [SerializeField] private float deathShake = 0.12f;
    [Header("Partículas")]
    [SerializeField] private ParticleSystem hitParticles;
    [SerializeField] private ParticleSystem bloodParticles;
    [Tooltip("Sai no lugar do sangue no golpe que mata. Vazio = usa o sangue normal")]
    [SerializeField] private ParticleSystem deathParticles;

    [Header("Som")]
    [Tooltip("Opcional: som do acerto")]
    [SerializeField] private SoundData hitSound;
    [Tooltip("Som do acerto de golpe de sombra. Vazio = usa o som normal")]
    [SerializeField] private SoundData shadowHitSound;

    private Health health;
    private CinemachineImpulseSource impulseSource;

    private void Awake()
    {
        health = GetComponent<Health>();
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }

    private void OnEnable() => health.OnHit += HandleHit;

    private void OnDisable() => health.OnHit -= HandleHit;

    private void HandleHit(HitInfo hit)
    {
        // Sem som de sombra próprio, usa o som normal
        if (hit.UsesShadowSound && shadowHitSound != null)
            AudioManager.TryPlay(shadowHitSound);
        else
            AudioManager.TryPlay(hitSound);

        // Golpe de sombra: só as partículas do acerto, sem congelar, tremer ou sangue
        if (hit.IsShadow)
        {
            SpawnParticles(hitParticles, hit);
            return;
        }

        GameManager.Instance.FreezeFrame(health.IsDead ? deathFreeze : hitFreeze);

        // A câmera treme na direção do golpe
        float shake = health.IsDead ? deathShake : hitShake;
        impulseSource.GenerateImpulseWithVelocity(hit.Direction * shake);
        SpawnParticles(hitParticles, hit);
        SpawnParticles(health.IsDead && deathParticles != null ? deathParticles : bloodParticles, hit);
    }

    // As partículas do prefab saem para a direita; aqui elas giram para a direção do golpe
    private void SpawnParticles(ParticleSystem particles, HitInfo hit)
    {
        if (particles == null) return;

        float angle = Mathf.Atan2(hit.Direction.y, hit.Direction.x) * Mathf.Rad2Deg;
        Instantiate(particles, hit.Point, Quaternion.Euler(0f, 0f, angle));
    }
}