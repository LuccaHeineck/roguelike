using UnityEngine;
using TMPro;

public class OpcaoModoTela : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI txtValor;

    private static readonly string[] nomes =
    {
        "Tela cheia",
        "Janela sem bordas",
        "Janela"
    };

    private static readonly FullScreenMode[] modos =
    {
        FullScreenMode.ExclusiveFullScreen,
        FullScreenMode.FullScreenWindow,
        FullScreenMode.Windowed
    };

    private const int IndicePadrao = 1; // Janela sem bordas

    private int indice;

    private void OnEnable()
    {
        indice = System.Array.IndexOf(modos, Screen.fullScreenMode);
        if (indice < 0)
            indice = IndicePadrao;

        AtualizarTexto();
    }

    public void Anterior()
    {
        indice = (indice - 1 + modos.Length) % modos.Length;
        Aplicar();
    }

    public void Proximo()
    {
        indice = (indice + 1) % modos.Length;
        Aplicar();
    }

    private void Aplicar()
    {
        Screen.fullScreenMode = modos[indice];
        AtualizarTexto();
    }

    private void AtualizarTexto()
    {
        txtValor.text = nomes[indice];
    }
}
