using System;
using UnityEngine;

[CreateAssetMenu(fileName = "RunState", menuName = "Game/Run State")]
public class RunState : ScriptableObject
{
    [Tooltip("Sala onde toda run nova começa")]
    [SerializeField] private RoomData firstRoom;

    public RoomData CurrentRoom { get; private set; }

    public event Action<RoomData> OnRoomChanged;

    public void StartNewRun() => GoTo(firstRoom);

    public void GoTo(RoomData room)
    {
        CurrentRoom = room;
        OnRoomChanged?.Invoke(room);
    }
}