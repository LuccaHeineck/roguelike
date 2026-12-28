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

    private ItemOffer offer;

    private void Awake()
    {
        interactionPopUp.SetActive(false);
    }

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

        // Sorteia só na primeira vez, para reabrir não trocar os itens
        if (offer == null && !CreateOffer())
            return;

        channel.Request(offer);
    }

    public bool CanInteract() => offer == null || !offer.IsExhausted;

    public void ActivatePopUp() => interactionPopUp.SetActive(true);
    public void DeactivatePopUp() => interactionPopUp.SetActive(false);

    private bool CreateOffer()
    {
        if (pool == null || pool.Count == 0)
        {
            Debug.LogWarning("[ItemOfferPoint] The item pool is empty or was not assigned.");
            return false;
        }

        offer = new ItemOffer(pool.PickRandom(cardCount), maxChoices);
        offer.Changed += OnOfferChanged;
        return true;
    }

    private void OnOfferChanged()
    {
        if (offer.IsExhausted)
            DeactivatePopUp();
    }
}
