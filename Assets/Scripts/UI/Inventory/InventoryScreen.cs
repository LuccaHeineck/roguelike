using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryScreen : MonoBehaviour
{
    [SerializeField] private InventoryPanel inventoryPanel;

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
            inventoryPanel.ShowInventory();
        else if (inventoryPanel.IsVisible())
            inventoryPanel.HideInventory();
    }
}
