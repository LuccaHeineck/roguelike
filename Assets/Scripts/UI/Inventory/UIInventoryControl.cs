using UnityEngine;
using UnityEngine.InputSystem;

public class UIInventoryControl : MonoBehaviour
{
    [SerializeField] private UIInventory UIInventory;

    void Update()
    {
        bool canShow = GameManager.Instance.CurrentState == GameManager.GameState.Playing;

        if (canShow && Keyboard.current.tabKey.isPressed)
        {
            if (!UIInventory.IsVisible())
                UIInventory.ShowInventory();
            return;
        }

        if (UIInventory.IsVisible())
            UIInventory.HideInventory();

    }
}
