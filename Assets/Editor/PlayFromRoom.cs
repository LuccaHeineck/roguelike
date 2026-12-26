using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Play com uma sala aberta: começa pela Gameplay, já com essa sala escolhida. Só existe no Editor
[InitializeOnLoad]
public static class PlayFromRoom
{
    private const string gameplayScenePath = "Assets/Scenes/Gameplay.unity";
    private const string runStatePath = "Assets/Data/Run/RunState.asset";
    private const string roomPathKey = "PlayFromRoom.RoomPath";

    static PlayFromRoom()
    {
        EditorApplication.playModeStateChanged += HandlePlayModeChanged;
    }

    // Antes do Play: descobre se a cena aberta é uma sala e, se for, troca a cena inicial
    private static void HandlePlayModeChanged(PlayModeStateChange change)
    {
        if (change != PlayModeStateChange.ExitingEditMode) return;

        string roomPath = FindRoomPath(SceneManager.GetActiveScene().name);
        bool isRoom = roomPath != "";

        // a sala é carregada do arquivo: o que não foi salvo não apareceria no Play
        if (isRoom && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            EditorApplication.isPlaying = false;
            return;
        }

        SessionState.SetString(roomPathKey, roomPath);
        EditorSceneManager.playModeStartScene = isRoom
            ? AssetDatabase.LoadAssetAtPath<SceneAsset>(gameplayScenePath)
            : null; // null: Play normal, na cena aberta
    }

    // Já no Play, antes dos Awake: o RoomLoader vai encontrar a sala escolhida
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ChooseRoom()
    {
        string roomPath = SessionState.GetString(roomPathKey, "");
        if (roomPath == "") return;

        RoomData room = AssetDatabase.LoadAssetAtPath<RoomData>(roomPath);
        AssetDatabase.LoadAssetAtPath<RunState>(runStatePath).GoTo(room);
    }

    private static string FindRoomPath(string sceneName)
    {
        foreach (string guid in AssetDatabase.FindAssets("t:RoomData"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            if (AssetDatabase.LoadAssetAtPath<RoomData>(path).SceneName == sceneName)
                return path;
        }

        return "";
    }
}
