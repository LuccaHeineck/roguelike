using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] private GameObject itemSelector;
    [SerializeField] private GameObject itemMarker;
    [SerializeField] private GameObject item;

    [HideInInspector] public string ID;
    [HideInInspector] public string title, description, effects;
    [HideInInspector] public Image image;
    [SerializeField] private GameObject backgroundQuantityText;
    [SerializeField] private TMP_Text quantityText;

    public event Action<InventorySlot>
    OnItemClicked, OnItemRightClicked, OnPointerExitItem;
    private bool empty = true;

    public void Awake()
    {
        image = item.GetComponent<Image>();

        ResetData();
        deactivateMarker();
        deactivateSelector();
        deactivateBackground();
    }

    // ======================================================

    public void SetData(InventoryStack stack)
    {
        this.gameObject.SetActive(true);
        item.gameObject.SetActive(true);
        empty = false;

        ItemData itemInv = stack.Item;

        this.ID = itemInv.ItemId;
        this.title = itemInv.ItemName;
        this.quantityText.text = $"{stack.Quantity}x";
        this.description = itemInv.ItemDescription;
        this.effects = itemInv.ItemEffectText;
        this.image.sprite = itemInv.ItemSprite;

        this.backgroundQuantityText.SetActive(stack.Quantity > 1);
    }

    public void ResetData()
    {
        item.SetActive(false);
        empty = true;
    }

    // ======================================================

    public void selectItemFromInventory() => this.activateSelector();

    public void activateSelector() => this.itemSelector.gameObject.SetActive(true);
    public void deactivateSelector() => this.itemSelector.gameObject.SetActive(false);

    public void activateMarker() => this.itemMarker.gameObject.SetActive(true);
    public void deactivateMarker() => this.itemMarker.gameObject.SetActive(false);
    private void deactivateBackground() => this.backgroundQuantityText.SetActive(false);


    // ======================================================

    public void OnPointerEnter()
    {
        if (empty || Mouse.current.leftButton.isPressed || Mouse.current.rightButton.isPressed)
            return;
        activateMarker();
    }

    public void OnPointerExit()
    {
        if (empty || Mouse.current.leftButton.isPressed || Mouse.current.rightButton.isPressed)
            return;
        deactivateMarker();
        OnPointerExitItem?.Invoke(this);
    }

    public void OnPointerClick(BaseEventData data)
    {
        PointerEventData pointerData = (PointerEventData)data;

        if (this.empty) return;

        if (pointerData.button == PointerEventData.InputButton.Right)
            OnItemRightClicked?.Invoke(this);
        else
            OnItemClicked?.Invoke(this);

    }

    // Arrastar itens ainda não existe; ao implementar, reative os eventos e os métodos abaixo
    // public event Action<InventorySlot> OnItemDroppedOn, OnItemBeginDrag, OnItemEndDrag;

    // public void OnBeginDrag()
    // {
    //     if (empty)
    //         return;
    //     OnItemBeginDrag?.Invoke(this);
    // }

    // public void OnEndDrag()
    // {
    //     OnItemEndDrag?.Invoke(this);
    // }

    // public void OnDroppedOn()
    // {
    //     OnItemDroppedOn?.Invoke(this);
    // }
}
