using Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

// Puxa a câmera na direção da mira, até um limite. Desligar este componente volta a câmera ao normal
public class CameraAimOffset : CinemachineExtension
{
    [Tooltip("Quanto a câmera acompanha a mira: 0 não acompanha, 0.5 fica no meio entre o centro e a mira")]
    [SerializeField, Range(0f, 1f)] private float followAmount = 0.25f;

    [Tooltip("O máximo que a câmera se afasta do player, em unidades (1 unidade = 16 pixels da arte)")]
    [SerializeField, Min(0f)] private float maxDistance = 3f;

    [Tooltip("Tempo aproximado para a câmera chegar, em segundos. Maior = mais suave")]
    [SerializeField, Min(0f)] private float smoothTime = 0.25f;

    private Vector2 targetOffset;
    private Vector2 currentOffset;
    private Vector2 offsetVelocity;

    // A Cinemachine chama isto a cada etapa da câmera; Body é a etapa que segue o player
    protected override void PostPipelineStageCallback(
        CinemachineVirtualCameraBase vcam, CinemachineCore.Stage stage, ref CameraState state, float deltaTime)
    {
        if (stage != CinemachineCore.Stage.Body || !Application.isPlaying) return;

        // Com um menu aberto, a câmera fica onde estava
        if (GameManager.Instance.CurrentState == GameManager.GameState.Playing)
            targetOffset = GetTargetOffset(state.Lens.OrthographicSize);

        // O tempo é zero no congelamento do golpe
        if (deltaTime > 0f)
            currentOffset = Vector2.SmoothDamp(
                currentOffset, targetOffset, ref offsetVelocity, smoothTime, Mathf.Infinity, deltaTime);

        state.PositionCorrection += (Vector3)currentOffset;
    }

    // Mede a mira a partir do centro da tela, e não no mundo: no mundo, mover a câmera
    // também moveria a mira, e uma ficaria puxando a outra
    private Vector2 GetTargetOffset(float cameraHalfHeight)
    {
        if (Mouse.current == null) return Vector2.zero;

        Vector2 screenCenter = new Vector2(Screen.width, Screen.height) / 2f;
        Vector2 fromCenter = Mouse.current.position.ReadValue() - screenCenter;
        Vector2 worldDistance = fromCenter / screenCenter.y * cameraHalfHeight;

        return Vector2.ClampMagnitude(worldDistance * followAmount, maxDistance);
    }
}
