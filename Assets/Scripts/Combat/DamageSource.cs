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
    private GameObject owner;

    public int Damage => Mathf.Max(1, damageProvider != null
        ? damageProvider.GetDamage()
        : baseDamage);

    // Quem deu o golpe; sem SetOwner, é o próprio objeto
    public GameObject Owner => owner != null ? owner : gameObject;

    private void Awake()
    {
        damageProvider = GetComponentInParent<IDamageProvider>();
    }

    public void SetOwner(GameObject newOwner)
    {
        owner = newOwner;
    }

    // Todo golpe passa por aqui: defesa, TakeHit e o aviso aos efeitos passivos de quem bateu
    public bool TryHit(Collider2D target, Vector2 direction, Vector2 point)
    => TryHit(target, direction, point, Damage);

    public bool TryHit(Collider2D target, Vector2 direction, Vector2 point, int damage)
    {
        if (target == null) return false;

        Health health = target.GetComponentInParent<Health>();
        if (health == null) return false;

        IDefenseProvider defenseProvider = health.GetComponent<IDefenseProvider>();
        int defense = defenseProvider != null ? defenseProvider.GetDefense() : 0;
        int finalDamage = DamageFormula.Calculate(damage, defense);

        if (!health.TakeHit(new HitInfo(finalDamage, direction, point))) return false;

        // Busca na hora do golpe: o controller pode ter sido criado depois deste objeto
        PassiveEffectController controller = Owner.GetComponentInParent<PassiveEffectController>();
        if (controller != null)
            controller.NotifyHitDealt(new HitEventData(health, target, finalDamage, point));

        return true;
    }
}