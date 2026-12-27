using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SettingsPanel : MonoBehaviour
{
    // Disparado quando o painel fecha (pelo botão ou pelo Esc)
    public event Action Closed;

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Close();
    }

    public void Open()
    {
        gameObject.SetActive(true);
    }

    public void Close()
    {
        if (!gameObject.activeSelf)
            return;

        gameObject.SetActive(false);

        // Salvar só ao fechar evita gravar no disco a cada clique nas opções
        PlayerPrefs.Save();

        Closed?.Invoke();
    }

    // Volta todas as opções do painel ao padrão, inclusive as que estão inativas
    public void RestoreDefaults()
    {
        foreach (ISettingOption option in GetComponentsInChildren<ISettingOption>(true))
            option.RestoreDefault();
    }

    public void Toggle()
    {
        if (gameObject.activeSelf)
            Close();
        else
            Open();
    }
}
