using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class OpcaoResolucao : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI txtValor;

    private static readonly Vector2Int[] opcoes =
    {
        new Vector2Int(1280, 720),
        new Vector2Int(1366, 768),
        new Vector2Int(1600, 900),
        new Vector2Int(1920, 1080),
        new Vector2Int(2560, 1440),
        new Vector2Int(3840, 2160)
    };

    private const int MaxOpcoes = 4;

    private readonly List<Vector2Int> resolucoes = new List<Vector2Int>();

    private Vector2Int atual;
    private int indice; // -1 quando a resolucao atual nao esta na lista

    private void OnEnable()
    {
        resolucoes.Clear();

        int larguraMonitor = Display.main.systemWidth;
        int alturaMonitor = Display.main.systemHeight;

        foreach (Vector2Int opcao in opcoes)
        {
            if (opcao.x <= larguraMonitor && opcao.y <= alturaMonitor)
                resolucoes.Add(opcao);
        }

        if (resolucoes.Count == 0)
            resolucoes.Add(opcoes[0]);

        // Mantem so as maiores, ainda em ordem crescente
        if (resolucoes.Count > MaxOpcoes)
            resolucoes.RemoveRange(0, resolucoes.Count - MaxOpcoes);

        atual = new Vector2Int(Screen.width, Screen.height);
        indice = resolucoes.IndexOf(atual);

        AtualizarTexto();
    }

    public void Anterior()
    {
        if (indice < 0)
        {
            // Primeira opcao menor que a atual; se nao houver, da a volta para a maior
            indice = resolucoes.Count - 1;
            for (int i = resolucoes.Count - 1; i >= 0; i--)
            {
                if (Comparar(resolucoes[i], atual) < 0)
                {
                    indice = i;
                    break;
                }
            }
        }
        else
        {
            indice = (indice - 1 + resolucoes.Count) % resolucoes.Count;
        }

        Aplicar();
    }

    public void Proximo()
    {
        if (indice < 0)
        {
            // Primeira opcao maior que a atual; se nao houver, da a volta para a menor
            indice = 0;
            for (int i = 0; i < resolucoes.Count; i++)
            {
                if (Comparar(resolucoes[i], atual) > 0)
                {
                    indice = i;
                    break;
                }
            }
        }
        else
        {
            indice = (indice + 1) % resolucoes.Count;
        }

        Aplicar();
    }

    private static int Comparar(Vector2Int a, Vector2Int b)
    {
        return a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y);
    }

    private void Aplicar()
    {
        Vector2Int r = resolucoes[indice];
        Screen.SetResolution(r.x, r.y, Screen.fullScreenMode);
        AtualizarTexto();
    }

    private void AtualizarTexto()
    {
        Vector2Int r = indice < 0 ? atual : resolucoes[indice];
        txtValor.text = $"{r.x}x{r.y}";
    }
}
