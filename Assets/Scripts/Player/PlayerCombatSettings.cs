using UnityEngine;

public enum AimMode { Movement, Mouse }

// Regras de combate do player que valem para qualquer skill
[CreateAssetMenu(fileName = "PlayerCombatSettings", menuName = "Game/Player Combat Settings")]
public class PlayerCombatSettings : ScriptableObject
{
    [SerializeField] private AimMode aimMode = AimMode.Mouse;

    public AimMode AimMode => aimMode;
}
