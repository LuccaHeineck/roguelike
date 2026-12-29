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
    [SerializeField] private RoomState roomState;
    [Tooltip("Fora da área da porta, senão o player volta na hora")]
    [SerializeField] private Transform arrivalPoint;

    [Header("Closed")]
    [SerializeField] private Color closedColor = new Color(0.35f, 0.35f, 0.35f);

    private SpriteRenderer spriteRenderer;
    private Color openColor;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
            openColor = spriteRenderer.color;
    }

    private void OnEnable()
    {
        roomState.OnExitOpened += UpdateColor;
    }

    private void OnDisable()
    {
        roomState.OnExitOpened -= UpdateColor;
    }

    private void Start()
    {
        if (runState.ArrivalDoorId == id && playerReference.Player != null)
            playerReference.Player.Teleport(arrivalPoint.position);

        UpdateColor();
    }

    // Escurece a porta enquanto a sala não foi concluída
    private void UpdateColor()
    {
        if (spriteRenderer == null) return;

        spriteRenderer.color = roomState.IsExitOpen ? openColor : closedColor;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!roomState.IsExitOpen) return;

        // só o corpo do player: slimes, hitboxes e o InteractionDetector não contam
        if (other.TryGetComponent(out PlayerControl _))
            runState.GoTo(targetRoom, targetDoorId);
    }
}