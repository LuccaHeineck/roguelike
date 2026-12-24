using System;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerReference", menuName = "Game/Player Reference")]
public class PlayerReference : ScriptableObject
{
    public PlayerControl Player { get; private set; }

    public event Action<PlayerControl> OnPlayerChanged;

    public void Register(PlayerControl player)
    {
        Player = player;
        OnPlayerChanged?.Invoke(player);
    }

    public void Unregister(PlayerControl player)
    {
        if (Player != player) return;

        Player = null;
        OnPlayerChanged?.Invoke(null);
    }
}