using UnityEngine;

public enum AimMode { Movement, Mouse }

// Regras de combate do player que valem para qualquer skill
[CreateAssetMenu(fileName = "PlayerCombatSettings", menuName = "Game/Player Combat Settings")]
public class PlayerCombatSettings : ScriptableObject
{
    [SerializeField] private AimMode aimMode = AimMode.Mouse;

    [Tooltip("Por quantos segundos um clique de ataque feito cedo demais ainda vale")]
    [SerializeField, Min(0f)] private float inputBuffer = 0.2f;

    public AimMode AimMode => aimMode;
    public float InputBuffer => inputBuffer;
}
