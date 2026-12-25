using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Fica na cena Gameplay e cuida de qual sala está carregada
public class RoomLoader : MonoBehaviour
{
    // campo provisório
    [SerializeField] private string firstRoom = "TestRoom01";

    private void Start() => StartCoroutine(LoadRoom(firstRoom));

    private IEnumerator LoadRoom(string roomName)
    {
        // espera a sala terminar de carregar
        yield return SceneManager.LoadSceneAsync(roomName, LoadSceneMode.Additive);

        // o que for criado com Instantiate nasce na cena ativa e some junto com a sala
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(roomName));
    }
}