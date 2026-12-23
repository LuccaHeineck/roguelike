using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private const int SourceCount = 8;

    private AudioSource[] sources;
    private int nextSource;

    // Cria o AudioManager antes da primeira cena, sem precisar de prefab
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance == null)
            new GameObject("AudioManager").AddComponent<AudioManager>();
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

        sources = new AudioSource[SourceCount];
        for (int i = 0; i < SourceCount; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f; // som 2D: mesmo volume em qualquer posição
            sources[i] = source;
        }
    }

    public void Play(SoundData sound)
    {
        if (sound == null)
        {
            Debug.LogWarning("[AudioManager] Play chamado sem SoundData.");
            return;
        }

        AudioClip clip = sound.GetRandomClip();
        if (clip == null)
        {
            Debug.LogWarning($"[AudioManager] '{sound.name}' não tem nenhum clip.", sound);
            return;
        }

        AudioSource source = GetSource();
        source.clip = clip;
        source.volume = sound.Volume;
        source.pitch = sound.GetRandomPitch();
        source.outputAudioMixerGroup = sound.OutputGroup;
        source.Play();
    }

    // Usa um AudioSource livre; se todos estiverem tocando, corta o próximo do rodízio
    private AudioSource GetSource()
    {
        foreach (AudioSource source in sources)
        {
            if (!source.isPlaying)
                return source;
        }

        AudioSource chosen = sources[nextSource];
        nextSource = (nextSource + 1) % sources.Length;
        return chosen;
    }
}
