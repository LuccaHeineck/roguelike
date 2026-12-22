using UnityEngine;

public class SettingsPanel : MonoBehaviour
{
    public void Abrir()
    {
        gameObject.SetActive(true);
    }

    public void Fechar()
    {
        gameObject.SetActive(false);
    }
}
