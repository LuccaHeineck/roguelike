using UnityEngine;
using TMPro;

public class ScreenModeOption : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI valueText;

    private static readonly string[] names =
    {
        "Tela cheia",
        "Janela sem bordas",
        "Janela"
    };

    private static readonly FullScreenMode[] modes =
    {
        FullScreenMode.ExclusiveFullScreen,
        FullScreenMode.FullScreenWindow,
        FullScreenMode.Windowed
    };

    private const int DefaultIndex = 1; // Janela sem bordas

    private int index;

    private void OnEnable()
    {
        index = System.Array.IndexOf(modes, Screen.fullScreenMode);
        if (index < 0)
            index = DefaultIndex;

        UpdateText();
    }

    public void Previous()
    {
        index = (index - 1 + modes.Length) % modes.Length;
        Apply();
    }

    public void Next()
    {
        index = (index + 1) % modes.Length;
        Apply();
    }

    private void Apply()
    {
        Screen.fullScreenMode = modes[index];
        UpdateText();
    }

    private void UpdateText()
    {
        valueText.text = names[index];
    }
}
