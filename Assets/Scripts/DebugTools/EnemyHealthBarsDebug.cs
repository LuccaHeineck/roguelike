#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Ferramenta de debug: barra de vida em cima dos inimigos, ligada e desligada com F3.
// Só existe no editor e em development build
public class EnemyHealthBarsDebug : MonoBehaviour
{
    private const string PrefsKey = "Debug.EnemyHealthBars";

    // Distância acima do inimigo, em unidades do mundo
    private const float WorldOffsetY = 1.1f;

    // Tamanhos em fração da altura da tela, para ficar legível em qualquer resolução
    private const float BarWidth = 0.08f;
    private const float BarHeight = 0.018f;
    private const float FontSize = 0.014f;

    private static EnemyHealthBarsDebug instance;

    private readonly List<Health> enemies = new List<Health>();
    private bool isOn;
    private GUIStyle labelStyle;

    // Cria-se sozinho antes da primeira cena, como o GameCursor
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (instance == null)
            new GameObject("[Debug] EnemyHealthBars").AddComponent<EnemyHealthBarsDebug>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        isOn = PlayerPrefs.GetInt(PrefsKey, 0) == 1;
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.f3Key.wasPressedThisFrame)
        {
            isOn = !isOn;
            PlayerPrefs.SetInt(PrefsKey, isOn ? 1 : 0);
        }

        enemies.Clear();
        if (!isOn) return;

        // Só ativos; o player e os mortos ficam de fora
        foreach (Health health in FindObjectsByType<Health>(FindObjectsSortMode.None))
        {
            if (!health.IsDead && !health.TryGetComponent(out PlayerControl _))
                enemies.Add(health);
        }
    }

    private void OnGUI()
    {
        if (!isOn || Event.current.type != EventType.Repaint) return;

        Camera camera = Camera.main;
        if (camera == null) return;

        float width = Screen.height * BarWidth;
        float height = Screen.height * BarHeight;

        if (labelStyle == null)
            labelStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter };
        labelStyle.fontSize = Mathf.Max(8, Mathf.RoundToInt(Screen.height * FontSize));
        labelStyle.normal.textColor = Color.white;

        Color previousColor = GUI.color;

        foreach (Health health in enemies)
        {
            // Pode ter sido destruído desde o último Update
            if (health == null || health.IsDead) continue;

            Vector3 screen = camera.WorldToScreenPoint(health.transform.position + Vector3.up * WorldOffsetY);
            if (screen.z < 0f) continue; // atrás da câmera

            // O Y do OnGUI começa em cima; o da tela, embaixo
            Rect background = new Rect(screen.x - width / 2f, Screen.height - screen.y - height / 2f, width, height);

            float ratio = Mathf.Clamp01((float)health.CurrentHealth / health.MaxHealth);
            Rect fill = new Rect(background.x, background.y, background.width * ratio, background.height);

            GUI.color = Color.black;
            GUI.DrawTexture(background, Texture2D.whiteTexture);
            GUI.color = Color.red;
            GUI.DrawTexture(fill, Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(background, $"{health.CurrentHealth}/{health.MaxHealth}", labelStyle);
        }

        GUI.color = previousColor;
    }
}
#endif
