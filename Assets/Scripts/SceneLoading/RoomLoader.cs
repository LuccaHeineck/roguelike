using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Fica na cena Gameplay e cuida de qual sala está carregada
public class RoomLoader : MonoBehaviour
{
    [SerializeField] private RunState runState;

    private void Start()
    {
        // sem sala escolhida: Play direto na Gameplay, sem passar pelo menu
        if (runState.CurrentRoom == null)
            runState.StartNewRun();

        StartCoroutine(LoadRoom(runState.CurrentRoom));
    }

    private IEnumerator LoadRoom(RoomData room)
    {
        // espera a sala terminar de carregar (aqui o yield funciona como um await)
        yield return SceneManager.LoadSceneAsync(room.SceneName, LoadSceneMode.Additive);

        // o que for criado com Instantiate nasce na cena ativa e some junto com a sala
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(room.SceneName));
    }
}