using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class AbilitySlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("References")]
    public Image iconImage;
    public GameObject tooltipObj;
    public TextMeshProUGUI tooltipText;

    [Header("Default icon for locked abilities")]
    public Sprite defaultLockedIcon; // arraste um sprite de cadeado aqui

    private AbilityData currentData;
    private RectTransform tooltipRt;

    void Awake()
    {
        if (iconImage == null)
        {
            Transform iconTransform = transform.Find("Icon");
            if (iconTransform != null)
                iconImage = iconTransform.GetComponent<Image>();
        }

        if (tooltipObj != null)
            tooltipRt = tooltipObj.GetComponent<RectTransform>();
    }

    public void Fill(AbilityData data)
    {
        currentData = data;
        gameObject.SetActive(true);

        if (iconImage == null) return;

        if (data.isLocked)
        {
            // Ícone genérico cinza
            iconImage.color = new Color(0.4f, 0.4f, 0.4f, 1f);
            iconImage.sprite = null;
        }
        else
        {
            // Ícone normal branco
            iconImage.color = Color.white;

            if (data.icon != null)
                iconImage.sprite = data.icon;
        }
    }

    public void Clear()
    {
        currentData = null;
        gameObject.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (currentData == null) return;

        // Muda o texto do tooltip dependendo do estado
        if (currentData.isLocked)
            tooltipText.text = $"<b>???</b>\n{currentData.lockedDescription}";
        else
            tooltipText.text = $"<b>{currentData.abilityName}</b>\n{currentData.description}";

        float width = 250f;
        float height = tooltipText.GetPreferredValues(
            tooltipText.text, width, 0).y + 20f;

        tooltipRt.sizeDelta = new Vector2(width, height);
        tooltipObj.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        tooltipObj.SetActive(false);
    }
}