using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ResolutionOption : MonoBehaviour, ISettingOption
{
    [SerializeField] private TextMeshProUGUI valueText;

    private static readonly Vector2Int[] options =
    {
        new Vector2Int(1280, 720),
        new Vector2Int(1366, 768),
        new Vector2Int(1600, 900),
        new Vector2Int(1920, 1080),
        new Vector2Int(2560, 1440),
        new Vector2Int(3840, 2160)
    };

    private const int MaxOptions = 4;

    private readonly List<Vector2Int> resolutions = new List<Vector2Int>();

    private Vector2Int current;
    private int index; // -1 quando a resolucao atual nao esta na lista

    private void OnEnable()
    {
        BuildResolutions();

        current = new Vector2Int(Screen.width, Screen.height);
        index = resolutions.IndexOf(current);

        UpdateText();
    }

    private void BuildResolutions()
    {
        resolutions.Clear();

        int monitorWidth = Display.main.systemWidth;
        int monitorHeight = Display.main.systemHeight;

        foreach (Vector2Int option in options)
        {
            if (option.x <= monitorWidth && option.y <= monitorHeight)
                resolutions.Add(option);
        }

        if (resolutions.Count == 0)
            resolutions.Add(options[0]);

        // Mantem so as maiores, ainda em ordem crescente
        if (resolutions.Count > MaxOptions)
            resolutions.RemoveRange(0, resolutions.Count - MaxOptions);
    }

    // Aplica a maior resolução junto com o modo padrão numa única chamada,
    // porque o Screen.fullScreenMode só muda no fim do frame e chamadas separadas se desfariam
    public void RestoreDefault()
    {
        // A lista pode estar vazia se esta opção nunca foi ativada
        if (resolutions.Count == 0)
            BuildResolutions();

        index = resolutions.Count - 1;
        current = resolutions[index];
        Screen.SetResolution(current.x, current.y, ScreenModeOption.DefaultMode);
        UpdateText();
    }

    public void Previous()
    {
        if (index < 0)
        {
            // Primeira opcao menor que a atual; se nao houver, da a volta para a maior
            index = resolutions.Count - 1;
            for (int i = resolutions.Count - 1; i >= 0; i--)
            {
                if (Compare(resolutions[i], current) < 0)
                {
                    index = i;
                    break;
                }
            }
        }
        else
        {
            index = (index - 1 + resolutions.Count) % resolutions.Count;
        }

        Apply();
    }

    public void Next()
    {
        if (index < 0)
        {
            // Primeira opcao maior que a atual; se nao houver, da a volta para a menor
            index = 0;
            for (int i = 0; i < resolutions.Count; i++)
            {
                if (Compare(resolutions[i], current) > 0)
                {
                    index = i;
                    break;
                }
            }
        }
        else
        {
            index = (index + 1) % resolutions.Count;
        }

        Apply();
    }

    private static int Compare(Vector2Int a, Vector2Int b)
    {
        return a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y);
    }

    private void Apply()
    {
        Vector2Int r = resolutions[index];
        Screen.SetResolution(r.x, r.y, Screen.fullScreenMode);
        UpdateText();
    }

    private void UpdateText()
    {
        Vector2Int r = index < 0 ? current : resolutions[index];
        valueText.text = $"{r.x}x{r.y}";
    }
}
