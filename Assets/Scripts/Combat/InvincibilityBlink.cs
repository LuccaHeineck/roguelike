using UnityEngine;

// Pisca o personagem enquanto ele está invencível depois de apanhar
[RequireComponent(typeof(Health), typeof(SpriteRenderer))]
public class InvincibilityBlink : MonoBehaviour
{
    [SerializeField, Min(0.02f)] private float interval = 0.1f;

    private Health health;
    private SpriteRenderer spriteRenderer;
    private float hitAt;

    private void Awake()
    {
        health = GetComponent<Health>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable() => health.OnHit += HandleHit;

    private void OnDisable()
    {
        health.OnHit -= HandleHit;
        spriteRenderer.enabled = true;
    }

    private void HandleHit(HitInfo hit) => hitAt = Time.time;

    private void Update()
    {
        // Conta a partir do golpe: começa sempre visível, para o flash branco aparecer
        int step = Mathf.FloorToInt((Time.time - hitAt) / interval);
        bool isHidden = health.IsInvincible && step % 2 == 1;

        spriteRenderer.enabled = !isHidden;
    }
}