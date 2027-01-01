using UnityEngine;
using UnityEngine.AI;

// Empurra quem apanha na direção do golpe, começando rápido e freando
[RequireComponent(typeof(Health))]
public class Knockback : MonoBehaviour
{
    [SerializeField, Min(0f)] private float distance = 1f;
    [SerializeField, Min(0.02f)] private float duration = 0.12f;

    // Velocidade do empurrão agora. O player usa isto; o inimigo anda pelo agente
    public Vector2 Velocity { get; private set; }

    private Health health;
    private NavMeshAgent agent;

    private Vector2 direction;
    private float timer;
    private float traveled;

    private void Awake()
    {
        health = GetComponent<Health>();
        agent = GetComponent<NavMeshAgent>();
        timer = duration;
    }

    private void OnEnable() => health.OnHit += HandleHit;

    private void OnDisable() => health.OnHit -= HandleHit;

    private void HandleHit(HitInfo hit)
    {
        // Golpe de sombra não empurra
        if (hit.IsShadow) return;

        direction = hit.Direction;
        timer = 0f;
        traveled = 0f;
    }

    private void Update()
    {
        if (Time.deltaTime <= 0f) return; // jogo congelado ou pausado

        Velocity = Vector2.zero;
        if (timer >= duration) return;

        timer += Time.deltaTime;

        float remaining = 1f - Mathf.Clamp01(timer / duration);
        float target = distance * (1f - remaining * remaining);

        Vector2 step = direction * (target - traveled);
        traveled = target;

        // O Move do agente respeita o NavMesh, então o empurrão não atravessa parede
        if (agent != null)
            agent.Move(step);
        else
            Velocity = step / Time.deltaTime;
    }
}
