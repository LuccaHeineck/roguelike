using UnityEngine;
using UnityEngine.InputSystem;

public class PauseScreen : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private SettingsPanel settingsPanel;

    // Frame em que as configurações fecharam, para o mesmo Esc não despausar o jogo
    private int settingsClosedFrame = -1;

    private void OnEnable()
    {
        if (settingsPanel != null)
            settingsPanel.Closed += OnSettingsClosed;
    }

    void Start()
    {
        pausePanel.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // O SettingsPanel cuida do próprio Esc; vale para qualquer ordem dos Updates
            if (IsSettingsOpen() || Time.frameCount == settingsClosedFrame)
                return;

            if (pausePanel.activeSelf)
                Resume();
            else if (GameManager.Instance.CurrentState == GameManager.GameState.Playing)
                Pause();
        }
    }

    public void Pause()
    {
        pausePanel.SetActive(true);
        GlobalUIBlurController.SetBlurActive(this, true);
        GameManager.Instance.PauseGame();
    }

    public void Resume()
    {
        pausePanel.SetActive(false);
        GlobalUIBlurController.SetBlurActive(this, false);
        GameManager.Instance.ResumeGame();
    }

    public void OpenSettings()
    {
        if (settingsPanel == null)
        {
            Debug.LogWarning("[PauseScreen] settingsPanel não foi atribuído.");
            return;
        }

        // O jogo continua pausado e com o blur; só troca os botões pelo painel
        pausePanel.SetActive(false);
        settingsPanel.Open();
    }

    private void OnSettingsClosed()
    {
        settingsClosedFrame = Time.frameCount;
        pausePanel.SetActive(true);
    }

    private bool IsSettingsOpen()
    {
        return settingsPanel != null && settingsPanel.gameObject.activeSelf;
    }

    public void QuitToMenu()
    {
        pausePanel.SetActive(false);
        GlobalUIBlurController.SetBlurActive(this, false);
        GameManager.Instance.QuitToMainMenu();
    }

    private void OnDisable()
    {
        if (settingsPanel != null)
            settingsPanel.Closed -= OnSettingsClosed;

        GlobalUIBlurController.SetBlurActive(this, false);
    }
}