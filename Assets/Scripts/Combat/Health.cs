using UnityEngine;
using System;

public interface IMaxHealthProvider
{
    int GetMaxHealth();
}

public interface ICurrentHealthState
{
    int CurrentHealth { get; set; }
}

public class Health : MonoBehaviour
{
    [Header("DEBUG (Read Only)")]
    [SerializeField] private int debugCurrentHealth;
    [SerializeField] private int debugMaxHealth;

    private IMaxHealthProvider maxHealthProvider;
    private ICurrentHealthState currentHealthState;
    [Tooltip("Ignorado em quem tem PlayerStats")]
    [SerializeField] private int baseMaxHealth = 10;
    [Tooltip("Segundos iframe depois de tomar hit. 0 = desligado")]
    [SerializeField, Min(0f)] private float invincibleTime = 0f;
    private float invincibleUntil;
    private int currentHealth;

    public int CurrentHealth
    {
        get => currentHealthState != null ? currentHealthState.CurrentHealth : currentHealth;
        private set
        {
            if (currentHealthState != null)
                currentHealthState.CurrentHealth = value;
            else
                currentHealth = value;

            debugCurrentHealth = value;
            debugMaxHealth = MaxHealth;
        }
    }
    public int MaxHealth => Mathf.Max(1, maxHealthProvider != null
        ? maxHealthProvider.GetMaxHealth()
        : baseMaxHealth);
    public bool IsDead { get; private set; }
    public bool IsInvincible => Time.time < invincibleUntil;
    // Quem está desviando (dash) não toma golpe, mas também não pisca
    public bool IsDodging { get; set; }
    public event Action OnDeath;
    public event Action OnDamage;
    public event Action<HitInfo> OnHit;  // só golpes
    public event Action OnHeal;
    public event Action<int, int> OnHealthChanged;  // (currentHealth, maxHealth)

    void Awake()
    {
        maxHealthProvider = GetComponent<IMaxHealthProvider>();
        currentHealthState = GetComponent<ICurrentHealthState>();
        CurrentHealth = MaxHealth;
        UpdateDebugValues();
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    // Devolve falso quando o golpe não entrou: morto, invencível ou desviando
    public bool TakeHit(HitInfo hit)
    {
        if (IsDead || IsInvincible || IsDodging) return false;

        invincibleUntil = Time.time + invincibleTime;
        TakeDamage(hit.Damage);
        OnHit?.Invoke(hit);
        return true;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        UpdateDebugValues();

        OnDamage?.Invoke();

        HitFlashShader flash = GetComponent<HitFlashShader>();
        if (flash != null)
            flash.Flash();

        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (CurrentHealth <= 0)
            Die();
    }

    public void Heal(int amount)
    {
        if (IsDead) return;

        CurrentHealth = Mathf.Min(CurrentHealth + amount, MaxHealth);
        UpdateDebugValues();
        OnHeal?.Invoke();
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void SyncCurrentHealthToMax()
    {
        if (IsDead) return;

        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);
        UpdateDebugValues();
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    private void UpdateDebugValues()
    {
        debugCurrentHealth = CurrentHealth;
        debugMaxHealth = MaxHealth;
    }

    private void Die()
    {
        if (IsDead) return;

        IsDead = true;
        OnDeath?.Invoke();

        //Debug.Log($"{gameObject.name} died");
    }
}