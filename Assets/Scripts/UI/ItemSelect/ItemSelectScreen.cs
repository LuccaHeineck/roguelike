// ItemSelectScreen.cs
using UnityEngine;
using UnityEngine.InputSystem;

public class ItemSelectScreen : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject screenRoot;
    [SerializeField] private ItemCard[] cards;         // arrasta os cards aqui
    [SerializeField] private PlayerReference playerReference;
    [SerializeField] private ItemOfferChannel offerChannel;

    private const string InteractActionName = "Interact";

    private ItemOffer currentOffer;
    private InputAction interactAction;
    private int openedFrame = -1;

    private bool IsOpen => currentOffer != null && screenRoot != null && screenRoot.activeSelf;

    private void Awake()
    {
        if (screenRoot == null)
        {
            Debug.LogError("[ItemSelectScreen] screenRoot was not assigned.");
            return;
        }

        // Se screenRoot for este mesmo objeto, desativar ele aqui tira o script do canal de ofertas
        if (screenRoot == gameObject)
        {
            Debug.LogWarning("[ItemSelectScreen] screenRoot points to the same object as the script. Use a child/panel as root.");
            return;
        }

        screenRoot.SetActive(false);
    }

    private void OnEnable()
    {
        if (offerChannel != null)
            offerChannel.Requested += Open;
        else
            Debug.LogWarning("[ItemSelectScreen] offerChannel was not assigned.");
    }

    private void OnDisable()
    {
        if (offerChannel != null)
            offerChannel.Requested -= Open;

        GlobalUIBlurController.SetBlurActive(this, false);
    }

    // No LateUpdate, depois do Update do PauseScreen: o mesmo Esc não abre o pause
    private void LateUpdate()
    {
        if (!IsOpen)
            return;

        bool escapePressed = Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;

        // O aperto que abriu a tela não pode fechá-la no mesmo frame
        bool interactPressed = interactAction != null
            && Time.frameCount != openedFrame
            && interactAction.WasPressedThisFrame();

        if (escapePressed || interactPressed)
            Close();
    }

    public void Open(ItemOffer offer)
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        if (offer == null || offer.IsExhausted)
            return;

        if (screenRoot == null)
        {
            Debug.LogWarning("[ItemSelectScreen] screenRoot is null.");
            return;
        }

        if (playerReference.Player == null)
        {
            Debug.LogWarning("[ItemSelectScreen] No player in the scene to receive the item.");
            return;
        }

        if (cards == null || cards.Length == 0)
        {
            Debug.LogWarning("[ItemSelectScreen] No card was assigned.");
            return;
        }

        currentOffer = offer;
        interactAction = FindInteractAction();
        openedFrame = Time.frameCount;
        RefreshCards();

        screenRoot.SetActive(true);

        GlobalUIBlurController.SetBlurActive(this, true);
        GameManager.Instance.PauseGame();
    }

    // A tecla fica definida só no arquivo de input, na action do player
    private InputAction FindInteractAction()
    {
        if (!playerReference.Player.TryGetComponent(out PlayerInput playerInput))
        {
            Debug.LogWarning("[ItemSelectScreen] The player has no PlayerInput.");
            return null;
        }

        InputAction action = playerInput.actions.FindAction(InteractActionName);
        if (action == null)
            Debug.LogWarning($"[ItemSelectScreen] Action '{InteractActionName}' not found.");

        return action;
    }

    // Mostra um card por item da oferta e esconde os que sobrarem
    private void RefreshCards()
    {
        for (int i = 0; i < cards.Length; i++)
        {
            if (cards[i] == null)
            {
                Debug.LogWarning($"[ItemSelectScreen] Card {i} is null.");
                continue;
            }

            bool hasItem = i < currentOffer.Items.Count;
            cards[i].gameObject.SetActive(hasItem);

            if (hasItem)
                cards[i].Setup(currentOffer.Items[i], OnItemSelected);
        }
    }

    private void OnItemSelected(ItemData itemData)
    {
        if (itemData == null || currentOffer == null)
        {
            Debug.LogWarning("[ItemSelectScreen] The selected item is null.");
            return;
        }

        PlayerControl player = playerReference.Player;

        if (player == null || !player.TryGetComponent(out PlayerInventory inventory))
        {
            Debug.LogWarning("[ItemSelectScreen] The player has no inventory to receive the selected item.");
            return;
        }

        // Só sai da oferta se coube no inventário
        if (inventory.TryAddItem(itemData, 1) <= 0)
        {
            Debug.LogWarning($"[ItemSelectScreen] No room in the inventory for {itemData.ItemName}.");
            return;
        }

        currentOffer.Take(itemData);
        Debug.Log($"[SELECTED] {itemData.ItemName}");

        if (currentOffer.IsExhausted)
            Close();
        else
            RefreshCards();
    }

    public void Close()
    {
        if (!IsOpen)
            return;

        screenRoot.SetActive(false);
        currentOffer = null;
        interactAction = null;

        GlobalUIBlurController.SetBlurActive(this, false);
        GameManager.Instance.ResumeGame();
    }
}
