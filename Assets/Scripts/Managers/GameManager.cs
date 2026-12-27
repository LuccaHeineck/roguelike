using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public enum GameState { Playing, Paused, GameOver, Inventory, Loading }
    public GameState CurrentState { get; private set; }
    public bool CanPause { get; private set; } = true;

    public event Action<GameState> OnStateChanged;
    private float freezeEndsAt;
    private bool isFrozen;

    // Precisamos disso, porque o GameManager é necessário em todas cenas, então ele precisa ser criado
    // antes de qualquer cena ser carregada. Se não fizermos isso, o GameManager só será criado quando a primeira cena que o contém for carregada.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null) return;

        new GameObject("GameManager").AddComponent<GameManager>();
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // único lugar que muda o estado do jogo
    private void ChangeState(GameState newState)
    {
        CurrentState = newState;
        UpdateTimeScale();
        OnStateChanged?.Invoke(newState);
    }

    private void Update()
    {
        if (isFrozen && Time.realtimeSinceStartup >= freezeEndsAt)
        {
            isFrozen = false;
            UpdateTimeScale();
        }
    }

    // Para o jogo por um instante quando um golpe acerta
    public void FreezeFrame(float duration)
    {
        if (duration <= 0f) return;

        // Vale o congelamento que terminar por último; eles não somam
        freezeEndsAt = Mathf.Max(freezeEndsAt, Time.realtimeSinceStartup + duration);
        isFrozen = true;
        UpdateTimeScale();
    }

    // único lugar que mexe no tempo do jogo
    private void UpdateTimeScale()
    {
        bool isRunning = CurrentState == GameState.Playing || CurrentState == GameState.Inventory;
        Time.timeScale = isRunning && !isFrozen ? 1f : 0f;
    }

    public void PauseGame()
    {
        if (!CanPause) return;

        ChangeState(GameState.Paused);
    }

    public void ResumeGame() => ChangeState(GameState.Playing);

    public void OpenInventory()
    {
        if (CurrentState == GameState.Playing)
            ChangeState(GameState.Inventory);
    }

    public void CloseInventory()
    {
        if (CurrentState == GameState.Inventory)
            ChangeState(GameState.Playing);
    }

    public void TriggerGameOver() => ChangeState(GameState.GameOver);

    public void LoadScene(string sceneName)
    {
        // Só despausa com a tela já preta, para o jogo não voltar a rodar durante o fade
        LevelLoader.Instance.LoadScene(sceneName, () => ChangeState(GameState.Playing));
    }

    public void QuitToMainMenu()
    {
        LoadScene("MainMenu");
    }

    public void SetCanPause(bool value)
    {
        CanPause = value;
    }

    public void StartLoading() => ChangeState(GameState.Loading);

    public void FinishLoading()
    {
        if (CurrentState == GameState.Loading)
            ChangeState(GameState.Playing);
    }
}