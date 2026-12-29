using UnityEngine;

// Regra que conclui a sala; sala sem objetivo fica sempre aberta
public abstract class RoomObjective : MonoBehaviour
{
    [SerializeField] protected RoomState roomState;
    [SerializeField] private RunState runState;

    private bool isComplete;

    protected virtual void OnEnable()
    {
        roomState.Lock();
    }

    protected virtual void OnDisable()
    {
        roomState.Unlock();
    }

    // Conta a sala uma vez só, mesmo que apareçam inimigos depois
    protected void Complete()
    {
        if (isComplete) return;

        isComplete = true;
        runState.CountClearedRoom();
        roomState.OpenExit();
        roomState.ReleaseReward();
    }
}
