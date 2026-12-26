using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Fica na cena Gameplay e cuida de qual sala está carregada
public class RoomLoader : MonoBehaviour
{
    [SerializeField] private RunState runState;
    [SerializeField] private float fadeTime = 0.6f;

    private string loadedScene;

    private void OnEnable() => runState.OnRoomChanged += HandleRoomChanged;
    private void OnDisable() => runState.OnRoomChanged -= HandleRoomChanged;

    private void Start()
    {
        // sem sala escolhida: Play direto na Gameplay, sem passar pelo menu
        if (runState.CurrentRoom == null)
            runState.StartNewRun(); // o aviso já carrega a sala
        else
            HandleRoomChanged(runState.CurrentRoom);
    }

    private void HandleRoomChanged(RoomData room)
    {
        GameManager.Instance.StartLoading(); // para o jogo já no começo do fade
        LevelLoader.Instance.RunWithFade(ChangeRoom(room), fadeTime);
    }

    private IEnumerator ChangeRoom(RoomData room)
    {
        if (!string.IsNullOrEmpty(loadedScene))
            yield return SceneManager.UnloadSceneAsync(loadedScene);

        loadedScene = room.SceneName;
        yield return SceneManager.LoadSceneAsync(loadedScene, LoadSceneMode.Additive);

        // o que for criado com Instantiate nasce na cena ativa e some junto com a sala
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(loadedScene));

        yield return null; // deixa a porta posicionar o player antes de o jogo voltar
        GameManager.Instance.FinishLoading();
    }
}