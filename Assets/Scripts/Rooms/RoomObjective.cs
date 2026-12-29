using UnityEngine;

// Regra que conclui a sala; sala sem objetivo fica sempre aberta
public abstract class RoomObjective : MonoBehaviour
{
    [SerializeField] protected RoomState roomState;

    protected virtual void OnEnable()
    {
        roomState.Lock();
    }

    protected virtual void OnDisable()
    {
        roomState.Unlock();
    }
}
