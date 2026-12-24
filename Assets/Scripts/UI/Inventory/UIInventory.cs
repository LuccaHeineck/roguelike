using System.Collections.Generic;
using UnityEngine;


public class UIInventory : PlayerBoundUI
{
    public Sprite defaultSlotSprite;

    [SerializeField] private UIItem UIItemPrefab;
    [SerializeField] private RectTransform UIInventoryGrid;
    [SerializeField] private UIDescription UIDescription;

    private PlayerInventory inventory;
    private List<UIItem> ListUIItems = new List<UIItem>();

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

        for (int i = 0; i < ListUIItems.Count; i++)
        {
            if (i < inventory.Stacks.Count)
                ListUIItems[i].SetData(inventory.Stacks[i]);
            else
                ListUIItems[i].ResetData();
        }
    }

    // só cria slots na primeira vez que a tela abre
    private void CreateMissingSlots()
    {
        while (ListUIItems.Count < inventory.MaxSlots)
        {
            UIItem uiItem = Instantiate(UIItemPrefab, Vector3.zero, Quaternion.identity);
            uiItem.transform.SetParent(UIInventoryGrid);
            ListUIItems.Add(uiItem);

            uiItem.OnItemClicked += HandleItemSelection;
            uiItem.OnItemRightClicked += HandleShowItemActions;
            uiItem.OnPointerExitItem += HandlePointerExit;
        }
    }

    public bool IsVisible() => gameObject.activeSelf;

    public void ShowInventory()
    {
        UIDescription.ResetDescription();
        gameObject.SetActive(true);
        Refresh();
    }

    public void HideInventory()
    {
        if (ListUIItems.Count > 0)
        {
            ListUIItems[lastItemSelected].desactivateSelector();
            ListUIItems[lastItemMarked].desactivateMarker();
        }
        gameObject.SetActive(false);
    }

    private void HandleItemSelection(UIItem item)
    {
        if (item == null) return;

        ListUIItems[lastItemSelected].desactivateSelector();
        lastItemSelected = item.transform.GetSiblingIndex();
        ListUIItems[lastItemSelected].activateSelector();

        UIDescription.SetDescription(item);
    }

    private void HandleShowItemActions(UIItem item)
    {

    }

    // private void HandleBeginDrag(UIItem item)
    // {
    // }

    // private void HandleEndDrag(UIItem item)
    // {
    // }

    // private void HandleSwap(UIItem item)
    // {
    // }

    private void HandlePointerExit(UIItem item) => lastItemMarked = item.transform.GetSiblingIndex();

}
