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
        Closed?.Invoke();
    }

    public void Toggle()
    {
        if (gameObject.activeSelf)
            Close();
        else
            Open();
    }
}
