using UnityEngine;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private SettingsPanel settingsPanel;

    public void OnNewGameClicked()
    {
        LevelLoader.Instance.LoadScene("FactionSelect");
    }

    public void ToggleSettings()
    {
        settingsPanel.Toggle();
    }

    public void OnQuitClicked()
    {
        Application.Quit();
        Debug.Log("Quit does not work in the Editor, so for now this log means it is OK");
    }
}