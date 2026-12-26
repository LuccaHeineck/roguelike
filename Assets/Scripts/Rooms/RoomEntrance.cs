using UnityEngine;

// Marca onde o player aparece ao entrar na sala
public class RoomEntrance : MonoBehaviour
{
    [SerializeField] private PlayerReference playerReference;
    [SerializeField] private RunState runState;

    private void Start()
    {
        // quem veio por uma porta é posicionado por ela
        if (!string.IsNullOrEmpty(runState.ArrivalDoorId)) return;

        if (playerReference.Player != null)
            playerReference.Player.transform.position = transform.position;
    }
}