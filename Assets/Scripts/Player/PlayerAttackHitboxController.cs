using UnityEngine;

public class PlayerAttackHitboxController : MonoBehaviour
{
    [SerializeField] private Transform attackPivot;
    [SerializeField] private Collider2D hitbox;

    private bool isStriking;

    // Verdadeiro depois que a animação liga a hitbox neste golpe
    public bool HasStruck { get; private set; }
    public Collider2D Hitbox => hitbox;

    // A hitbox é desenhada apontando para a direita; o pivot gira para a direção do golpe
    public void StartStrike(Vector2 direction)
    {
        isStriking = true;
        HasStruck = false;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        attackPivot.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void EndStrike()
    {
        isStriking = false;
        DisableHitbox();
    }

    // Chamados pela animação. Se o golpe foi cancelado, a hitbox não liga
    private void EnableHitbox()
    {
        hitbox.enabled = isStriking;
        if (isStriking)
            HasStruck = true;
    }

    private void DisableHitbox() => hitbox.enabled = false;

    // Algumas animações de ataque ainda chamam este nome
    private void DisableAll() => DisableHitbox();
}