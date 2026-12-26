using System;
using UnityEngine;

[CreateAssetMenu(fileName = "RunState", menuName = "Game/Run State")]
public class RunState : ScriptableObject
{
    [Tooltip("Sala onde toda run nova começa")]
    [SerializeField] private RoomData firstRoom;

    public RoomData CurrentRoom { get; private set; }
    public string ArrivalDoorId { get; private set; }

    public event Action<RoomData> OnRoomChanged;

    // O asset pode guardar os valores do Play anterior no Editor: começa sempre limpo
    private void OnEnable()
    {
        CurrentRoom = null;
        ArrivalDoorId = "";
    }

    public void StartNewRun() => GoTo(firstRoom);

    public void GoTo(RoomData room, string doorId = "")
    {
        ArrivalDoorId = doorId;
        CurrentRoom = room;
        OnRoomChanged?.Invoke(room);
    }
}