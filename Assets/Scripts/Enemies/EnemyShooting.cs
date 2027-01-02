using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    [SerializeField] private PlayerReference playerReference;
    [SerializeField] private RangedWeapon weapon;
    [SerializeField] private Transform weaponHolder;

    public void Shoot()
    {
        if (playerReference.Player == null) return;

        Vector2 target = playerReference.Player.BodyCollider.bounds.center;
        weaponHolder.right = target - (Vector2)weaponHolder.position;
        weapon.TryFire(target);
    }
}