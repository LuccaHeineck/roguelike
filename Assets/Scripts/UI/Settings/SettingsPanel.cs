using UnityEngine;
using UnityEngine.InputSystem;

public class SettingsPanel : MonoBehaviour
{
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Fechar();
    }

    public void Abrir()
    {
        gameObject.SetActive(true);
    }

    public void Fechar()
    {
        gameObject.SetActive(false);
    }

    public void Alternar()
    {
        if (gameObject.activeSelf)
            Fechar();
        else
            Abrir();
    }
}
