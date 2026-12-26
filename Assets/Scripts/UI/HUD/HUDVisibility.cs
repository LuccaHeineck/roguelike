using UnityEngine;

// Mostra o objeto só enquanto o jogo está rolando ou trocando de sala
[RequireComponent(typeof(CanvasGroup))]
public class HUDVisibility : MonoBehaviour
{
    private CanvasGroup canvasGroup;

    private void Awake() => canvasGroup = GetComponent<CanvasGroup>();

    private void OnEnable()
    {
        GameManager.Instance.OnStateChanged += HandleStateChanged;
        HandleStateChanged(GameManager.Instance.CurrentState);
    }

    private void OnDisable() => GameManager.Instance.OnStateChanged -= HandleStateChanged;

    private void HandleStateChanged(GameManager.GameState newState)
    {
        bool isVisible = newState == GameManager.GameState.Playing || newState == GameManager.GameState.Loading;
        canvasGroup.alpha = isVisible ? 1f : 0f;
    }
}