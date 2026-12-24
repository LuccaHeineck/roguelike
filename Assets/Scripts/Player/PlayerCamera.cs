using Cinemachine;
using UnityEngine;

// Faz a câmera virtual seguir o player atual, sem precisar ligar os dois na cena.
[RequireComponent(typeof(CinemachineVirtualCamera))]
public class PlayerCamera : MonoBehaviour
{
    [SerializeField] private PlayerReference playerReference;

    private CinemachineVirtualCamera virtualCamera;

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
    }

    private void Follow(PlayerControl player)
    {
        virtualCamera.Follow = player != null ? player.transform : null;
    }
}