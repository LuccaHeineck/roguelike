using UnityEngine;

[RequireComponent(typeof(Health))]
public class ExperienceReward : MonoBehaviour
{
    [SerializeField] private PlayerReference playerReference;
    [SerializeField] private int amount = 150;

    private Health health;

    private void Awake() => health = GetComponent<Health>();

    private void OnEnable() => health.OnDeath += GiveExperience;

    private void OnDisable() => health.OnDeath -= GiveExperience;

    private void GiveExperience()
    {
        PlayerControl player = playerReference.Player;

        if (player != null && player.TryGetComponent(out Experience experience))
            experience.AddXP(amount);
    }
}