using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "RunState", menuName = "Game/Run State")]
public class RunState : ScriptableObject
{
    [Tooltip("Sala onde toda run nova começa")]
    [SerializeField] private RoomData firstRoom;

    public RoomData CurrentRoom { get; private set; }
    public string ArrivalDoorId { get; private set; }

    // Salas em que a recompensa já foi pega nesta run
    private readonly HashSet<RoomData> claimedRewards = new();
    public bool IsRewardClaimed => claimedRewards.Contains(CurrentRoom);

    public event Action<RoomData> OnRoomChanged;

    // Ofertas de itens da run, só em memória, para a sala não sortear de novo ao recarregar
    private readonly Dictionary<string, ItemOffer> itemOffers = new Dictionary<string, ItemOffer>();

    // O asset pode guardar os valores do Play anterior no Editor: começa sempre limpo
    private void OnEnable()
    {
        CurrentRoom = null;
        ArrivalDoorId = "";
        claimedRewards.Clear();
        itemOffers.Clear();
    }

    public void StartNewRun()
    {
        claimedRewards.Clear();
        itemOffers.Clear();
        GoTo(firstRoom);
    }

    public void ClaimReward() => claimedRewards.Add(CurrentRoom);

    public void GoTo(RoomData room, string doorId = "")
    {
        ArrivalDoorId = doorId;
        CurrentRoom = room;
        OnRoomChanged?.Invoke(room);
    }

    public bool TryGetItemOffer(string pointId, out ItemOffer offer)
    {
        return itemOffers.TryGetValue(GetItemOfferKey(pointId), out offer);
    }

    public void SaveItemOffer(string pointId, ItemOffer offer)
    {
        itemOffers[GetItemOfferKey(pointId)] = offer;
    }

    // Junta a sala ao id, para salas diferentes poderem usar o mesmo id
    private string GetItemOfferKey(string pointId)
    {
        string roomName = CurrentRoom != null ? CurrentRoom.SceneName : "";
        return $"{roomName}/{pointId}";
    }
}