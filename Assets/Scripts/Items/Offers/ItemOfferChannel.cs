using System;
using UnityEngine;

// Liga quem oferece itens à tela de escolha, sem um conhecer o outro
[CreateAssetMenu(fileName = "ItemOfferChannel", menuName = "Game/Items/Item Offer Channel")]
public class ItemOfferChannel : ScriptableObject
{
    public event Action<ItemOffer> Requested;

    public void Request(ItemOffer offer)
    {
        Requested?.Invoke(offer);
    }
}
