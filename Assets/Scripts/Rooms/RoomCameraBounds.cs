using UnityEngine;

// Limite da câmera nesta sala: ela não mostra nada fora do polígono.
// O colisor pode ficar desligado: só o desenho dele é usado, e assim ninguém bate nele
[RequireComponent(typeof(PolygonCollider2D))]
public class RoomCameraBounds : MonoBehaviour
{
    [SerializeField] private RoomState roomState;

    private PolygonCollider2D area;

    private void Awake()
    {
        area = GetComponent<PolygonCollider2D>();
    }

    private void OnEnable() => roomState.SetCameraBounds(area);

    private void OnDisable() => roomState.ClearCameraBounds(area);
}
