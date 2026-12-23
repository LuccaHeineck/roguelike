using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private SettingsPanel settingsPanel;

    public void BotaoNovoJogo()
    {
        LevelLoader.Instance.LoadScene("FactionSelect");
    }

    public void ToggleSettings()
    {
        settingsPanel.Toggle();
    }

    public void BotaoSair()
    {
        Application.Quit();
        Debug.Log("Quit não funciona em editor, então por enquanto esse log representa OK");
    }
}