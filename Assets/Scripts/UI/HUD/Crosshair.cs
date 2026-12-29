using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Mira que segue o mouse no lugar do cursor do jogo, só enquanto o jogo está rolando
[RequireComponent(typeof(Image))]
public class Crosshair : MonoBehaviour
{
    private Image image;

    private void Awake() => image = GetComponent<Image>();

    private void OnEnable()
    {
        GameManager.Instance.OnStateChanged += HandleStateChanged;
        HandleStateChanged(GameManager.Instance.CurrentState);
    }

    private void OnDisable()
    {
        GameManager.Instance.OnStateChanged -= HandleStateChanged;
        // Os menus precisam do cursor de volta
        SetCursorVisible(true);
    }

    private void Update()
    {
        if (Mouse.current == null) return;

        // Meio pixel a mais, porque o tamanho é ímpar: assim as bordas caem em pixels inteiros
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        transform.position = new Vector2(Mathf.Floor(mousePosition.x) + 0.5f, Mathf.Floor(mousePosition.y) + 0.5f);
    }

    private void HandleStateChanged(GameManager.GameState newState)
    {
        bool isPlaying = newState == GameManager.GameState.Playing;
        image.enabled = isPlaying;
        SetCursorVisible(!isPlaying);
    }

    // Ao fechar o jogo, o GameCursor pode ser destruído antes da mira
    private static void SetCursorVisible(bool isVisible)
    {
        if (GameCursor.Instance != null)
            GameCursor.Instance.SetVisible(isVisible);
    }
}