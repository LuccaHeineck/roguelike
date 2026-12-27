using UnityEngine;

// A música pertence à cena: começa quando ela abre e some aos poucos quando ela é trocada
public class SceneMusic : MonoBehaviour
{
    [SerializeField] private SoundData music;

    private void Start()
    {
        AudioManager.Instance.PlayMusic(music);
    }

    private void OnDestroy()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.StopMusic();
    }
}
