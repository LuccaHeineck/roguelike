using UnityEngine;

public interface IDamageProvider
{
    int GetDamage();
}

public class DamageSource : MonoBehaviour
{
    [Tooltip("Ignorado em quem tem PlayerStats")]
    [SerializeField] private int baseDamage = 1;
    private IDamageProvider damageProvider;

    public int Damage => Mathf.Max(1, damageProvider != null
        ? damageProvider.GetDamage()
        : baseDamage);

    private void Awake()
    {
        damageProvider = GetComponentInParent<IDamageProvider>();
    }
}