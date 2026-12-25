using System;
using UnityEngine;

[CreateAssetMenu(fileName = "RunState", menuName = "Game/Run State")]
public class RunState : ScriptableObject
{
    public RoomData CurrentRoom { get; private set; }

    public event Action<RoomData> OnRoomChanged;

    public void GoTo(RoomData room)
    {
        CurrentRoom = room;
        OnRoomChanged?.Invoke(room);
    }
}