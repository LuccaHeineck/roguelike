using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CharacterCard : MonoBehaviour
{
    [Header("Card references")]
    public Image imgCharacter;
    public TextMeshProUGUI txtName;

    private CharacterData currentData;
    private System.Action<int> onClicked; // callback genérico
    private int myIndex;

    public void Fill(CharacterData data, System.Action<int> callback, int index)
    {
        currentData = data;
        onClicked = callback;
        myIndex = index;

        gameObject.SetActive(true);
        txtName.text = data.characterName;

        if (data.image != null)
            imgCharacter.sprite = data.image;
    }

    public void Clear()
    {
        currentData = null;
        onClicked = null;
        gameObject.SetActive(false);
    }

    public void OnClick()
    {
        onClicked?.Invoke(myIndex);
    }
}