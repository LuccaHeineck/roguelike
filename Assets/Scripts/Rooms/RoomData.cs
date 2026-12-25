using UnityEngine;

// Uma sala do jogo. Cada sala tem um asset deste tipo.
[CreateAssetMenu(fileName = "RoomData", menuName = "Game/Room Data")]
public class RoomData : ScriptableObject
{
    [Tooltip("Igual ao nome do arquivo da cena")]
    [SerializeField] private string sceneName;

    public string SceneName => sceneName;
}