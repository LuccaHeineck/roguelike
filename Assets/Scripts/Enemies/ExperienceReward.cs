using UnityEngine;

[RequireComponent(typeof(Health))]
public class ExperienceReward : MonoBehaviour
{
    [SerializeField] private PlayerReference playerReference;
    [SerializeField] private int amount = 150;

    private Health health;

    private void Awake() => health = GetComponent<Health>();

    private void OnEnable() => health.OnDeath += HandleDeath;

    private void OnDisable() => health.OnDeath -= HandleDeath;

    // Qualquer morte conta, inclusive por queimadura
    private void HandleDeath()
    {
        PlayerControl player = playerReference.Player;
        if (player == null)
            return;

        if (player.TryGetComponent(out Experience experience))
            experience.AddXP(amount);

        if (player.TryGetComponent(out PassiveEffectController controller))
            controller.NotifyEnemyKilled(health);
    }
}