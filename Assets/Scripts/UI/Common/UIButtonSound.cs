using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonSound : MonoBehaviour, IPointerEnterHandler
{
    [SerializeField] private SoundData hoverSound; // opcional
    [SerializeField] private SoundData clickSound; // opcional

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(OnClick);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button.IsInteractable())
            AudioManager.TryPlay(hoverSound);
    }

    // onClick dispara com mouse, teclado (Enter/Espaço) e controle
    private void OnClick()
    {
        AudioManager.TryPlay(clickSound);
    }
}
