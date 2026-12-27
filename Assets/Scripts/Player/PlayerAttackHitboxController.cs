using UnityEngine;

public class PlayerAttackHitboxController : MonoBehaviour
{
    [SerializeField] private Transform attackPivot;
    [SerializeField] private Collider2D hitbox;

    // A hitbox é desenhada apontando para a direita; o pivot gira para a direção do golpe
    public void SetDirection(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        attackPivot.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    public void EnableHitbox() => hitbox.enabled = true;
    public void DisableHitbox() => hitbox.enabled = false;

    // Algumas animações de ataque ainda chamam este nome
    private void DisableAll() => DisableHitbox();
}