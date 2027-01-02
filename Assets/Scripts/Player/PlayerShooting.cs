using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] private RangedWeapon Weapon;
    private Transform WeaponHolder;
    private Camera mainCamera;
    private Vector2 mousePosition;

    void Awake()
    {
        mainCamera = Camera.main;
        WeaponHolder = Weapon.transform.parent;
    }

    void Update()
    {
        if (Mouse.current == null) return;

        // Com o WeaponHolder desligado no prefab, o player fica sem a arma
        if (!Weapon.gameObject.activeInHierarchy) return;

        // Pausado, no inventário ou na tela de morte o player não mira nem atira
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        mousePosition = GetMousePosition();
        Aim();

        if (Mouse.current.leftButton.isPressed)
            Weapon.TryFire(mousePosition);
    }

    private Vector2 GetMousePosition()
    {
        Vector3 mouseScreen = Mouse.current.position.ReadValue();
        mouseScreen.z = WeaponHolder.position.z - mainCamera.transform.position.z;

        return mainCamera.ScreenToWorldPoint(mouseScreen);
    }

    private void Aim()
    {
        Vector2 direction = mousePosition - (Vector2)WeaponHolder.position;

        WeaponHolder.right = direction;

        Vector3 scale = WeaponHolder.localScale;
        scale.y = direction.x < 0 ? -Mathf.Abs(scale.y) : Mathf.Abs(scale.y);
        WeaponHolder.localScale = scale;
    }
}