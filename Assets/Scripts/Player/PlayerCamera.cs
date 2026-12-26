using Cinemachine;
using UnityEngine;

// Faz a câmera virtual seguir o player atual, sem precisar ligar os dois na cena.
[RequireComponent(typeof(CinemachineVirtualCamera))]
public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private PlayerReference playerReference;

    private CinemachineVirtualCamera virtualCamera;
    private PlayerControl currentPlayer;

    private void Awake()
    {
        virtualCamera = GetComponent<CinemachineVirtualCamera>();
    }

    private void OnEnable()
    {
        playerReference.OnPlayerChanged += Follow;
        Follow(playerReference.Player);
    }

    private void OnDisable()
    {
        playerReference.OnPlayerChanged -= Follow;
        Follow(null);
    }

    private void Follow(PlayerControl player)
    {
        if (currentPlayer != null)
            currentPlayer.OnTeleported -= SnapToPlayer;

        currentPlayer = player;

        if (currentPlayer != null)
            currentPlayer.OnTeleported += SnapToPlayer;

        virtualCamera.Follow = currentPlayer != null ? currentPlayer.transform : null;
    }

    // Faz a câmera esquecer onde estava: ela pula direto para o player, sem deslizar
    private void SnapToPlayer() => virtualCamera.PreviousStateIsValid = false;
}
