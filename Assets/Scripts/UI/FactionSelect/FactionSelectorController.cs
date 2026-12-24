using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FactionSelectorController : MonoBehaviour
{
    [Header("Registered factions")]
    public FactionData[] factions;

    [Header("UI — Header")]
    public TextMeshProUGUI txtFactionName;

    [Header("UI — Left Panel")]
    public Image imgFaction;
    public TextMeshProUGUI txtDescription;

    [Header("UI — Abilities")]
    public AbilitySlot[] abilitySlots;

    private int currentIndex = 0;

    void Start()
    {
        UpdateUI();
    }

    public void OnPreviousClicked()
    {
        currentIndex--;
        if (currentIndex < 0)
            currentIndex = factions.Length - 1;
        UpdateUI();
    }

    public void OnNextClicked()
    {
        currentIndex++;
        if (currentIndex >= factions.Length)
            currentIndex = 0;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (factions.Length == 0) return;

        FactionData faction = factions[currentIndex];

        txtFactionName.text = faction.factionName;
        txtDescription.text = faction.description;

        if (faction.image != null)
            imgFaction.sprite = faction.image;

        // Preenche todos os 9 slots sempre
        for (int i = 0; i < abilitySlots.Length; i++)
        {
            if (i < faction.abilities.Length && faction.abilities[i] != null)
                abilitySlots[i].Fill(faction.abilities[i]);
            else
                abilitySlots[i].Clear(); // oculta slots sem habilidade
        }
    }

    public void OnChooseClicked()
    {
        // Salva índice da facção para a próxima cena ler
        PlayerPrefs.SetInt("SelectedFaction", currentIndex);
        LevelLoader.Instance.LoadScene("CharacterSelect");
    }

    public void OnBackClicked()
    {
        LevelLoader.Instance.LoadScene("MainMenu");
    }
}