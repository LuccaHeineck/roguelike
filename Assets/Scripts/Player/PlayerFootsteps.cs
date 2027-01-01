using UnityEngine;

// Som dos passos: toca quando o pé toca o chão na animação de corrida.
// Pelo tempo da animação, e não por Animation Events: o blend tree tocaria em dobro
// na diagonal, e as sombras usam o mesmo Animator Controller
[RequireComponent(typeof(PlayerControl))]
public class PlayerFootsteps : MonoBehaviour
{
    private static readonly int RunningStateHash = Animator.StringToHash("Running Blend Tree");

    [Tooltip("Opcional: som do passo no chão atual")]
    [SerializeField] private SoundData stepSound;
    [Tooltip("Momento da primeira pisada, em fração do ciclo da corrida")]
    [SerializeField, Range(0f, 1f)] private float firstStep = 0.375f;
    [Tooltip("Momento da segunda pisada, em fração do ciclo da corrida")]
    [SerializeField, Range(0f, 1f)] private float secondStep = 0.875f;

    private PlayerControl player;
    private bool hasPreviousTime;
    private float previousTime;

    private void Awake()
    {
        player = GetComponent<PlayerControl>();
    }

    // Depois do Animator: lê o tempo já atualizado neste frame
    private void LateUpdate()
    {
        if (!TryGetRunTime(out float time))
        {
            // Fora da corrida: esquece o anterior, para não tocar ao voltar
            hasPreviousTime = false;
            return;
        }

        // Começou a correr agora: só guarda o tempo
        if (!hasPreviousTime)
        {
            previousTime = time;
            hasPreviousTime = true;
            return;
        }

        bool hasStepped = HasCrossed(previousTime, time, firstStep) || HasCrossed(previousTime, time, secondStep);
        previousTime = time;

        // No máximo um passo por frame
        if (hasStepped)
            AudioManager.TryPlay(stepSound);
    }

    // Tempo da corrida, se o player estiver no RunState e o Animator no estado da corrida
    private bool TryGetRunTime(out float time)
    {
        time = 0f;

        StateMachine stateMachine = player.StateMachine;
        if (stateMachine == null || stateMachine.CurrentState != player.RunState) return false;

        Animator animator = player.Animator;
        if (animator == null || !animator.isActiveAndEnabled) return false;

        AnimatorStateInfo info = animator.GetCurrentAnimatorStateInfo(0);
        if (info.shortNameHash != RunningStateHash) return false;

        time = info.normalizedTime;
        return true;
    }

    // normalizedTime cresce 1 por ciclo: passou do momento se mudou a volta contada a partir dele
    private static bool HasCrossed(float previous, float current, float moment)
        => Mathf.Floor(current - moment) > Mathf.Floor(previous - moment);
}
