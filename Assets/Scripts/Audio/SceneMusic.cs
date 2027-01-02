using UnityEngine;

// A música pertence à cena: começa quando ela abre e some aos poucos quando ela é trocada
public class SceneMusic : MonoBehaviour
{
    [SerializeField] private SoundData music;
    [Tooltip("Segundos para a música subir ao começar. 0 = começa no volume cheio")]
    [SerializeField, Min(0f)] private float fadeInTime = 0f;

    private void Start()
    {
        AudioManager.Instance.PlayMusic(music, fadeInTime);
    }

    private void OnDestroy()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.StopMusic();
    }
}
