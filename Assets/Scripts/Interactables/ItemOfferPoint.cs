using System.Collections.Generic;
using UnityEngine;

// Ponto que oferece itens ao interagir, como a estátua da sala segura
public class ItemOfferPoint : MonoBehaviour, IInteractable
{
    [SerializeField] private ItemPool pool;
    [SerializeField] private int cardCount = 3;
    [Tooltip("0 = sem limite")]
    [SerializeField] private int maxChoices = 1;
    [SerializeField] private ItemOfferChannel channel;
    [SerializeField] private GameObject interactionPopUp;
    [Tooltip("Para achar o inventário do player")]
    [SerializeField] private PlayerReference playerReference;

    [Header("Run")]
    [Tooltip("Nome deste ponto dentro da sala, sem repetir")]
    [SerializeField] private string id;
    [SerializeField] private RunState runState;

    private ItemOffer offer;

    private void Awake()
    {
        interactionPopUp.SetActive(false);
    }

    private void Start()
    {
        if (!CanRemember())
        {
            Debug.LogWarning($"[ItemOfferPoint] '{name}' has no id or runState: the offer will not last the whole run.");
            return;
        }

        if (runState.TryGetItemOffer(id, out ItemOffer savedOffer))
            UseOffer(savedOffer);
    }

    // A oferta vive mais que o ponto: sem tirar a inscrição, ela chamaria um ponto destruído
    private void OnDestroy()
    {
        if (offer != null)
            offer.Changed -= OnOfferChanged;
    }

    public void Interact()
    {
        if (!CanInteract())
            return;

        if (channel == null)
        {
            Debug.LogWarning("[ItemOfferPoint] channel was not assigned.");
            return;
        }

        PlayerInventory inventory = FindInventory();

        // Sorteia só na primeira vez, para reabrir não trocar os itens
        if (offer == null)
        {
            if (!CreateOffer(inventory))
                return;
        }
        else
        {
            offer.RemoveUnavailable(inventory);
        }

        // Todos os itens ficaram indisponíveis: não abre a tela
        if (offer.IsExhausted)
            return;

        channel.Request(offer);
    }

    public bool CanInteract() => offer == null || !offer.IsExhausted;

    public void ActivatePopUp() => interactionPopUp.SetActive(true);
    public void DeactivatePopUp() => interactionPopUp.SetActive(false);

    private PlayerInventory FindInventory()
    {
        if (playerReference == null || playerReference.Player == null)
            return null;

        return playerReference.Player.TryGetComponent(out PlayerInventory inventory) ? inventory : null;
    }

    private bool CreateOffer(PlayerInventory inventory)
    {
        if (pool == null || pool.Count == 0)
        {
            Debug.LogWarning("[ItemOfferPoint] The item pool is empty or was not assigned.");
            return false;
        }

        List<ItemData> picked = pool.PickRandom(cardCount, inventory);
        if (picked.Count == 0)
        {
            Debug.LogWarning("[ItemOfferPoint] No item in the pool can be received by the player.");
            return false;
        }

        UseOffer(new ItemOffer(picked, maxChoices));

        if (CanRemember())
            runState.SaveItemOffer(id, offer);

        return true;
    }

    private bool CanRemember() => runState != null && !string.IsNullOrEmpty(id);

    private void UseOffer(ItemOffer newOffer)
    {
        if (offer == newOffer)
            return;

        // Troca a inscrição para nunca ficar inscrito duas vezes
        if (offer != null)
            offer.Changed -= OnOfferChanged;

        offer = newOffer;
        offer.Changed += OnOfferChanged;
    }

    private void OnOfferChanged()
    {
        if (offer.IsExhausted)
            DeactivatePopUp();
    }
}
