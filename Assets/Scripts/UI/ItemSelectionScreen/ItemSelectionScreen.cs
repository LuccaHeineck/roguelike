// ItemSelectionScreen.cs
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class ItemSelectionScreen : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject screenRoot;
    [SerializeField] private ItemCardUI[] cards;         // arrasta os 3 cards aqui
    [SerializeField] private PlayerReference playerReference;

    [Header("Item pool")]
    [SerializeField] private List<ItemData> itemPool;      // arrasta todos os ItemData aqui

    [Header("Debug Input")]
    [SerializeField] private Key openSelectionKey = Key.B;

    private const int DefaultCardCount = 3;

    private void Awake()
    {
        if (screenRoot == null)
        {
            Debug.LogError("[ItemSelectionScreen] screenRoot was not assigned.");
            return;
        }

        // Se screenRoot for este mesmo objeto, desativar ele aqui mata o Update e o atalho B nunca dispara.
        if (screenRoot == gameObject)
        {
            Debug.LogWarning("[ItemSelectionScreen] screenRoot points to the same object as the script. Use a child/panel as root so it can be opened with B.");
            return;
        }

        Close();
    }

    private void Update()
    {
        if (screenRoot != null && screenRoot.activeSelf)
        {
            return;
        }

        // botão temporário para abrir — depois você troca por outro gatilho
        if (Keyboard.current != null && Keyboard.current[openSelectionKey].wasPressedThisFrame)
            Open();
    }

    public void Open()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.Playing)
            return;

        if (screenRoot == null)
        {
            Debug.LogWarning("[ItemSelectionScreen] screenRoot is null.");
            return;
        }

        if (playerReference.Player == null)
        {
            Debug.LogWarning("[ItemSelectionScreen] No player in the scene to receive the item.");
            return;
        }

        if (cards == null || cards.Length == 0)
        {
            Debug.LogWarning("[ItemSelectionScreen] No card was assigned.");
            return;
        }

        int cardCount = Mathf.Min(DefaultCardCount, cards.Length);

        if (itemPool == null || itemPool.Count < cardCount)
        {
            Debug.LogWarning($"The item pool needs at least {cardCount} items.");
            return;
        }

        List<ItemData> selected = PickRandom(cardCount);

        for (int i = 0; i < cardCount; i++)
        {
            if (cards[i] == null)
            {
                Debug.LogWarning($"[ItemSelectionScreen] Card {i} is null.");
                continue;
            }

            cards[i].Setup(selected[i], OnItemSelected);
        }

        screenRoot.SetActive(true);

        GlobalUIBlurController.SetBlurActive(this, true);
        GameManager.Instance.PauseGame();
    }

    private void OnItemSelected(ItemData itemData)
    {
        if (itemData == null)
        {
            Debug.LogWarning("[ItemSelectionScreen] The selected item is null.");
            return;
        }

        PlayerControl player = playerReference.Player;

        if (player == null || !player.TryGetComponent(out PlayerInventory inventory))
        {
            Debug.LogWarning("[ItemSelectionScreen] The player has no inventory to receive the selected item.");
            return;
        }

        inventory.TryAddItem(itemData, 1);
        Debug.Log($"[SELECTED] {itemData.ItemName}");

        Close();

        GlobalUIBlurController.SetBlurActive(this, false);
        GameManager.Instance.ResumeGame();
    }

    private List<ItemData> PickRandom(int count)
    {
        // copia a pool para não modificar a original
        List<ItemData> pool = new List<ItemData>(itemPool);
        List<ItemData> result = new List<ItemData>();

        for (int i = 0; i < count; i++)
        {
            int index = Random.Range(0, pool.Count);
            result.Add(pool[index]);
            pool.RemoveAt(index); // evita repetir o mesmo item
        }

        return result;
    }

    public void Close()
    {
        if (screenRoot != null)
        {
            screenRoot.SetActive(false);
        }
    }
}