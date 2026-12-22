using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIXPBar : MonoBehaviour
{
    [Header("Referências")]
    public Experience experience;
    public Image xpBarFill;
    public TextMeshProUGUI txtXP;
    public TextMeshProUGUI txtNivel;

    private CanvasGroup canvasGroup;
    private UIInventory inventory;
    private bool isInventoryBar;

    private void Awake()
    {
        isInventoryBar = GetComponentInParent<UIInventory>(true) != null;

        if (!isInventoryBar)
        {
            canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup == null)
                canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
    }

    private void OnEnable()
    {
        experience.OnLevelUp += AtualizarNivel;
        txtNivel.text = $"{experience.Nivel}";
    }

    private void OnDisable()
    {
        experience.OnLevelUp -= AtualizarNivel;
    }

    private void Update()
    {
        AtualizarVisibilidade();
        AtualizarBarra();
    }

    private void AtualizarVisibilidade()
    {
        if (isInventoryBar) return;

        bool inventarioAberto = inventory != null && inventory.IsVisible();
        bool jogando = GameManager.Instance.CurrentState == GameManager.GameState.Playing;

        canvasGroup.alpha = (jogando && !inventarioAberto) ? 1f : 0f;
    }

    private void AtualizarBarra()
    {
        if (experience == null) return;

        float progresso = (float)experience.XpAtual / experience.XpNecessario;
        xpBarFill.fillAmount = progresso;

        txtXP.text = $"{experience.XpAtual}/{experience.XpNecessario}";
    }


    public void AtualizarNivel(int novoNivel)
    {
        txtNivel.text = $"{novoNivel}";
    }

    private void Start()
    {
        if (!isInventoryBar)
            inventory = FindFirstObjectByType<UIInventory>(FindObjectsInactive.Include);

        txtNivel.text = $"{experience.Nivel}";
        AtualizarBarra();
    }
}