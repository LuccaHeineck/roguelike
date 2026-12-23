using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader Instance { get; private set; }

    public Animator transition;
    public float transitionTime = 1f;

    private CanvasGroup fadeGroup;
    private bool isLoading;

    // Cria o LevelLoader antes da primeira cena, a partir de Assets/Resources/LevelLoader.prefab
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance == null)
            Instantiate(Resources.Load<LevelLoader>("LevelLoader"));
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
        fadeGroup = GetComponentInChildren<CanvasGroup>();
    }

    // beforeLoad roda com a tela já preta, logo antes da troca de cena
    public void LoadScene(string sceneName, Action beforeLoad = null)
    {
        if (isLoading) return;

        StartCoroutine(LoadSceneRoutine(sceneName, beforeLoad));
    }

    private IEnumerator LoadSceneRoutine(string sceneName, Action beforeLoad)
    {
        isLoading = true;
        fadeGroup.blocksRaycasts = true; // evita cliques durante o fade

        transition.SetTrigger("Start");
        yield return new WaitForSecondsRealtime(transitionTime); // funciona com o jogo pausado

        beforeLoad?.Invoke();
        SceneManager.LoadSceneAsync(sceneName);

        // A cena carrega no próximo frame; o segundo evita que a demora do carregamento pule o fade
        yield return null;
        yield return null;

        transition.SetTrigger("End");
        fadeGroup.blocksRaycasts = false;
        isLoading = false;
    }
}
