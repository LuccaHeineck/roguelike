using UnityEngine;

// Marca um inimigo hostil, que precisa ser derrotado para concluir a sala
[RequireComponent(typeof(Health))]
public class RoomEnemy : MonoBehaviour
{
    [SerializeField] private RoomState roomState;

    private Health health;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        roomState.AddEnemy(this);
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDeath -= HandleDeath;
        roomState.RemoveEnemy(this);
    }

    private void HandleDeath()
    {
        roomState.DefeatEnemy(this);
    }
}
