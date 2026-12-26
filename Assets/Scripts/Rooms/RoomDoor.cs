using UnityEngine;

// Porta de uma sala: leva o player para outra porta e o recebe quando ele chega por ela
public class RoomDoor : MonoBehaviour
{
    [Tooltip("Nome desta porta dentro da sala, sem repetir")]
    [SerializeField] private string id;

    [Header("Destination")]
    [SerializeField] private RoomData targetRoom;
    [SerializeField] private string targetDoorId;

    [Header("References")]
    [SerializeField] private RunState runState;
    [SerializeField] private PlayerReference playerReference;
    [Tooltip("Fora da área da porta, senão o player volta na hora")]
    [SerializeField] private Transform arrivalPoint;

    private void Start()
    {
        if (runState.ArrivalDoorId == id && playerReference.Player != null)
            playerReference.Player.transform.position = arrivalPoint.position;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // só o corpo do player: slimes, hitboxes e o InteractionDetector não contam
        if (other.TryGetComponent(out PlayerControl _))
            runState.GoTo(targetRoom, targetDoorId);
    }
}