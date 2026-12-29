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

    // Posição da sala atual no andar, começando em 1
    public int RoomNumber { get; private set; }

    // Salas com objetivo concluído nesta run
    public int ClearedRoomCount { get; private set; }

    // A recompensa da sala atual já foi pega
    public bool IsRewardClaimed { get; private set; }

    public event Action<RoomData> OnRoomChanged;

    // Ofertas de itens da sala atual, para ela não sortear de novo ao reabrir
    private readonly Dictionary<string, ItemOffer> itemOffers = new Dictionary<string, ItemOffer>();

    // O asset pode guardar os valores do Play anterior no Editor: começa sempre limpo
    private void OnEnable()
    {
        CurrentRoom = null;
        ArrivalDoorId = "";
        RoomNumber = 0;
        ClearedRoomCount = 0;
        ClearRoomMemory();
    }

    public void StartNewRun()
    {
        RoomNumber = 0;
        ClearedRoomCount = 0;
        GoTo(firstRoom);
    }

    public void ClaimReward() => IsRewardClaimed = true;

    public void GoTo(RoomData room, string doorId = "")
    {
        ArrivalDoorId = doorId;
        CurrentRoom = room;

        ClearRoomMemory();
        RoomNumber++;
        LogProgress();

        OnRoomChanged?.Invoke(room);
    }

    public void CountClearedRoom()
    {
        ClearedRoomCount++;
        LogProgress();
    }

    public bool TryGetItemOffer(string pointId, out ItemOffer offer)
    {
        return itemOffers.TryGetValue(pointId, out offer);
    }

    public void SaveItemOffer(string pointId, ItemOffer offer)
    {
        itemOffers[pointId] = offer;
    }

    // Não se volta para uma sala, então só a atual precisa ser lembrada
    private void ClearRoomMemory()
    {
        IsRewardClaimed = false;
        itemOffers.Clear();
    }

    // Provisório, até o mapa mostrar o progresso
    private void LogProgress()
    {
        Debug.Log($"[RunState] Room {RoomNumber}, cleared {ClearedRoomCount}");
    }
}