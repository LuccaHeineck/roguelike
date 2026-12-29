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

    // O asset pode guardar os valores do Play anterior no Editor: começa sempre limpo
    private void OnEnable()
    {
        CurrentRoom = null;
        ArrivalDoorId = "";
        claimedRewards.Clear();
    }

    public void StartNewRun()
    {
        claimedRewards.Clear();
        GoTo(firstRoom);
    }

    public void ClaimReward() => claimedRewards.Add(CurrentRoom);

    public void GoTo(RoomData room, string doorId = "")
    {
        ArrivalDoorId = doorId;
        CurrentRoom = room;
        OnRoomChanged?.Invoke(room);
    }
}