using UnityEngine;

// Mostra o objeto só enquanto o jogo está rolando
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
        canvasGroup.alpha = newState == GameManager.GameState.Playing ? 1f : 0f;
    }
}