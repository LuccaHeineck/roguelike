using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader Instance { get; private set; }

    public Animator transition;
    public float transitionTime = 1f;

    private CanvasGroup fadeGroup;
    private bool isLoading;

    // o que falta fazer enquanto a tela está preta
    private readonly Queue<IEnumerator> pendingWork = new Queue<IEnumerator>();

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

        RunWithFade(LoadSceneWork(sceneName, beforeLoad), transitionTime);
    }

    // Escurece, faz o trabalho e clareia. Com a tela já preta, o trabalho entra na fila
    public void RunWithFade(IEnumerator work, float fadeTime)
    {
        pendingWork.Enqueue(work);

        if (!isLoading)
            StartCoroutine(FadeRoutine(fadeTime));
    }

    private IEnumerator LoadSceneWork(string sceneName, Action beforeLoad)
    {
        beforeLoad?.Invoke();
        yield return SceneManager.LoadSceneAsync(sceneName);
    }

    private IEnumerator FadeRoutine(float fadeTime)
    {
        isLoading = true;
        fadeGroup.blocksRaycasts = true; // evita cliques durante o fade

        transition.speed = 1f / fadeTime; // as animações duram 1 segundo
        transition.SetTrigger("Start");
        yield return new WaitForSecondsRealtime(fadeTime); // funciona com o jogo pausado

        while (pendingWork.Count > 0)
        {
            yield return pendingWork.Dequeue();
            yield return null; // deixa os Start rodarem: eles podem pedir mais trabalho
        }

        yield return null; // evita que a demora do carregamento pule o fade

        transition.SetTrigger("End");
        fadeGroup.blocksRaycasts = false;
        isLoading = false;
    }
}
