using UnityEngine;
using UnityEngine.InputSystem;

public class UIInventoryControl : MonoBehaviour
{
    [SerializeField] private UIInventory UIInventory;

    private void OnEnable() => GameManager.Instance.OnStateChanged += HandleStateChanged;
    private void OnDisable() => GameManager.Instance.OnStateChanged -= HandleStateChanged;

    private void Update()
    {
        if (Keyboard.current.tabKey.isPressed)
            GameManager.Instance.OpenInventory();
        else
            GameManager.Instance.CloseInventory();
    }

    private void HandleStateChanged(GameManager.GameState newState)
    {
        if (newState == GameManager.GameState.Inventory)
            UIInventory.ShowInventory();
        else if (UIInventory.IsVisible())
            UIInventory.HideInventory();
    }
}
