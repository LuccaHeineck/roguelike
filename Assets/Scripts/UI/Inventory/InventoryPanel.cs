using System.Collections.Generic;
using UnityEngine;


public class InventoryPanel : PlayerBoundUI
{
    public Sprite defaultSlotSprite;

    [SerializeField] private InventorySlot slotPrefab;
    [SerializeField] private RectTransform slotGrid;
    [SerializeField] private DescriptionPanel descriptionPanel;

    private PlayerInventory inventory;
    private List<InventorySlot> slots = new List<InventorySlot>();

    private int lastItemSelected = 0, lastItemMarked = 0;

    void Awake()
    {
        gameObject.SetActive(false);
    }

    protected override void Bind(PlayerControl player)
    {
        inventory = player.GetComponent<PlayerInventory>();
        inventory.OnInventoryChanged += Refresh;
    }

    protected override void Unbind(PlayerControl player)
    {
        inventory.OnInventoryChanged -= Refresh;
        inventory = null;
    }

    // redesenha todos os slots
    private void Refresh()
    {
        if (inventory == null) return;

        CreateMissingSlots();

        for (int i = 0; i < slots.Count; i++)
        {
            if (i < inventory.Stacks.Count)
                slots[i].SetData(inventory.Stacks[i]);
            else
                slots[i].ResetData();
        }
    }

    // só cria slots na primeira vez que a tela abre
    private void CreateMissingSlots()
    {
        while (slots.Count < inventory.MaxSlots)
        {
            InventorySlot slot = Instantiate(slotPrefab, Vector3.zero, Quaternion.identity);
            slot.transform.SetParent(slotGrid);
            slots.Add(slot);

            slot.OnItemClicked += HandleItemSelection;
            slot.OnItemRightClicked += HandleShowItemActions;
            slot.OnPointerExitItem += HandlePointerExit;
        }
    }

    public bool IsVisible() => gameObject.activeSelf;

    public void ShowInventory()
    {
        descriptionPanel.ResetDescription();
        gameObject.SetActive(true);
        Refresh();
    }

    public void HideInventory()
    {
        if (slots.Count > 0)
        {
            slots[lastItemSelected].deactivateSelector();
            slots[lastItemMarked].deactivateMarker();
        }
        gameObject.SetActive(false);
    }

    private void HandleItemSelection(InventorySlot item)
    {
        if (item == null) return;

        slots[lastItemSelected].deactivateSelector();
        lastItemSelected = item.transform.GetSiblingIndex();
        slots[lastItemSelected].activateSelector();

        descriptionPanel.SetDescription(item);
    }

    private void HandleShowItemActions(InventorySlot item)
    {

    }

    // private void HandleBeginDrag(InventorySlot item)
    // {
    // }

    // private void HandleEndDrag(InventorySlot item)
    // {
    // }

    // private void HandleSwap(InventorySlot item)
    // {
    // }

    private void HandlePointerExit(InventorySlot item) => lastItemMarked = item.transform.GetSiblingIndex();

}
