using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterSelectScreen : MonoBehaviour
{
    [Header("All factions — same list as FactionSelect")]
    public FactionData[] factions;

    [Header("UI — Header")]
    public TextMeshProUGUI txtFactionName;

    [Header("UI — Character cards (3 slots)")]
    public CharacterCard[] cards;

    [Header("UI — Buttons")]
    public UnityEngine.UI.Button btnPlay;

    [Header("Run")]
    [SerializeField] private RunState runState;

    [Header("UI — Right Panel")]
    public GameObject rightPanel;
    public Image imgCharacter;
    public TextMeshProUGUI txtCharacterName;
    public TextMeshProUGUI txtCharacterDescription;
    public Image imgWeapon;
    public TextMeshProUGUI txtWeaponName;
    public TextMeshProUGUI txtWeaponDescription;

    private FactionData currentFaction;
    private int selectedCharacter = -1;

    void Start()
    {
        // Lê a facção que o jogador escolheu na tela anterior
        int factionIndex = PlayerPrefs.GetInt("SelectedFaction", 0);

        if (factionIndex < factions.Length)
            currentFaction = factions[factionIndex];

        rightPanel.SetActive(false); // começa oculto
        btnPlay.interactable = false;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (currentFaction == null) return;

        txtFactionName.text = currentFaction.factionName;

        for (int i = 0; i < cards.Length; i++)
        {
            if (i < currentFaction.characters.Length && currentFaction.characters[i] != null)
            {
                cards[i].Fill(currentFaction.characters[i], SelectCharacter, i);
            }
            else
                cards[i].Clear();
        }
    }

    // Chamado pelo CharacterCard ao ser clicado
    public void SelectCharacter(int index)
    {
        selectedCharacter = index;
        CharacterData p = currentFaction.characters[index];

        rightPanel.SetActive(true);
        btnPlay.interactable = true;

        txtCharacterName.text = p.characterName;
        txtCharacterDescription.text = p.description;
        txtWeaponName.text = p.weaponName;
        txtWeaponDescription.text = p.weaponDescription;

        if (p.image != null)
            imgCharacter.sprite = p.image;

        if (p.weaponIcon != null)
            imgWeapon.sprite = p.weaponIcon;
    }

    public void OnConfirmClicked()
    {
        if (selectedCharacter == -1)
        {
            return;
        }
        PlayerPrefs.SetInt("SelectedCharacter", selectedCharacter);
        runState.StartNewRun();
        LevelLoader.Instance.LoadScene("Gameplay");
    }

    public void OnBackClicked()
    {
        LevelLoader.Instance.LoadScene("FactionSelect");
    }
}
