using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public enum GameState { Playing, Paused, GameOver }
    public GameState CurrentState { get; private set; }
    public bool CanPause { get; private set; } = true;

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

    public void PauseGame()
    {
        if (!CanPause) return;

        CurrentState = GameState.Paused;
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        CurrentState = GameState.Playing;
        Time.timeScale = 1f;
    }

    public void TriggerGameOver()
    {
        CurrentState = GameState.GameOver;
        Time.timeScale = 0f;
    }

    public void LoadScene(string sceneName)
    {
        // Só despausa com a tela já preta, para o jogo não voltar a rodar durante o fade
        LevelLoader.Instance.LoadScene(sceneName, () =>
        {
            CurrentState = GameState.Playing;
            Time.timeScale = 1f;
        });
    }

    public void QuitToMainMenu()
    {
        LoadScene("MainMenu");
    }

    public void SetCanPause(bool value)
    {
        CanPause = value;
    }
}