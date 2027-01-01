using UnityEngine;

// Passiva da raça do player, ativa a run inteira
public class RacePassive : MonoBehaviour
{
    [Tooltip("Efeito passivo da raça")]
    [SerializeField] private PassiveEffect effect;

    private PassiveEffectController controller;

    private void Start()
    {
        if (effect == null) return;

        controller = PassiveEffectController.GetOrCreate(gameObject);
        controller.Add(effect, this, 1);
    }

    private void OnDestroy()
    {
        if (controller != null && effect != null)
            controller.Remove(effect, this, 1);
    }
}
