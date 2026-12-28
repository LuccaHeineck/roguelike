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

        UseOffer(new ItemOffer(pool.PickRandom(cardCount), maxChoices));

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
