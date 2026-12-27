using UnityEngine;
using TMPro;

public class ScreenModeOption : MonoBehaviour, ISettingOption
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

    public static FullScreenMode DefaultMode => modes[DefaultIndex];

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

    // Não mexe na tela: o ResolutionOption aplica modo e resolução juntos numa só chamada,
    // porque o Screen.fullScreenMode só muda no fim do frame e um desfaria o outro
    public void RestoreDefault()
    {
        index = DefaultIndex;
        UpdateText();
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
