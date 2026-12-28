using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Cursor do jogo, desenhado num canvas para acompanhar a resolução.
// O tamanho e o sprite ficam em Assets/Resources/GameCursor.prefab
public class GameCursor : MonoBehaviour
{
    public static GameCursor Instance { get; private set; }

    [SerializeField] private Image image;

    private Texture2D blankCursor;

    // Cria o GameCursor antes da primeira cena, para ele valer em todas
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance == null)
            Instantiate(Resources.Load<GameCursor>("GameCursor"));
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        HideSystemCursor();
    }

    private void OnDestroy()
    {
        if (Instance != this) return;

        Instance = null;
        Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
        Cursor.visible = true;
        Destroy(blankCursor);
    }

    private void Update()
    {
        if (Mouse.current != null)
            image.transform.position = Mouse.current.position.ReadValue();
    }

    // A mira esconde o cursor enquanto está na tela
    public void SetVisible(bool isVisible) => image.enabled = isVisible;

    // No editor, o Esc mostra o cursor do sistema mesmo com visible = false; por isso ele também fica transparente
    private void HideSystemCursor()
    {
        const int size = 32;
        blankCursor = new Texture2D(size, size, TextureFormat.RGBA32, false);
#if UNITY_EDITOR
        blankCursor.alphaIsTransparency = true;
#endif
        Color32[] pixels = new Color32[size * size];
        // Com todos os pixels em alfa 0, o Windows pode ignorar a transparência e mostrar um quadrado
        pixels[0].a = 1;
        blankCursor.SetPixels32(pixels);
        blankCursor.Apply();

        Cursor.SetCursor(blankCursor, Vector2.zero, CursorMode.Auto);
        Cursor.visible = false;
    }
}
