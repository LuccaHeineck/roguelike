using UnityEngine;
using TMPro;

public class VolumeOption : MonoBehaviour, ISettingOption
{
    [SerializeField] private TextMeshProUGUI valueText;
    [SerializeField] private string parameter = AudioManager.MasterVolume;

    private const int Step = 10;

    private int volume;

    private void OnEnable()
    {
        volume = AudioManager.Instance.GetVolume(parameter);
        UpdateText();
    }

    public void Previous()
    {
        volume = Mathf.Max(volume - Step, 0);
        Apply();
    }

    public void Next()
    {
        volume = Mathf.Min(volume + Step, 100);
        Apply();
    }

    public void RestoreDefault()
    {
        volume = AudioManager.DefaultVolume;
        Apply();
    }

    private void Apply()
    {
        AudioManager.Instance.SetVolume(parameter, volume);
        UpdateText();
    }

    private void UpdateText()
    {
        valueText.text = $"{volume}%";
    }
}
