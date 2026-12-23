using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIXPBar : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private PlayerReference playerReference;
    private Experience experience;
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
        playerReference.OnPlayerChanged += HandlePlayerChanged;
        HandlePlayerChanged(playerReference.Player);
    }

    private void OnDisable()
    {
        playerReference.OnPlayerChanged -= HandlePlayerChanged;
        HandlePlayerChanged(null);
    }

    private void HandlePlayerChanged(PlayerControl player)
    {
        // solta o player antigo
        if (experience != null)
            experience.OnLevelUp -= AtualizarNivel;

        experience = player != null ? player.GetComponent<Experience>() : null;

        if (experience == null) return;

        // segue o player novo
        experience.OnLevelUp += AtualizarNivel;
        AtualizarNivel(experience.Nivel);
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

        AtualizarBarra();
    }
}