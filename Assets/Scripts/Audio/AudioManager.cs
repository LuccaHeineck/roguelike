using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    // Parâmetros expostos do MainMixer (também usados como chave no PlayerPrefs)
    public const string MasterVolume = "MasterVolume";
    public const string MusicVolume = "MusicVolume";
    public const string SFXVolume = "SFXVolume";

    public const int DefaultVolume = 100;

    private const int SourceCount = 8;
    private const float MinDecibels = -80f;

    private AudioMixer mixer;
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

        mixer = Resources.Load<AudioMixer>("MainMixer");
        if (mixer == null)
            Debug.LogWarning("[AudioManager] MainMixer not found in Resources. Volume control will not work.");
    }

    // No Awake a Unity ignora o SetFloat do mixer, por isso os volumes salvos são aplicados aqui
    private void Start()
    {
        if (Instance != this)
            return;

        ApplyVolume(MasterVolume, GetVolume(MasterVolume));
        ApplyVolume(MusicVolume, GetVolume(MusicVolume));
        ApplyVolume(SFXVolume, GetVolume(SFXVolume));
    }

    public int GetVolume(string parameter)
    {
        return Mathf.Clamp(PlayerPrefs.GetInt(parameter, DefaultVolume), 0, 100);
    }

    public void SetVolume(string parameter, int percent)
    {
        percent = Mathf.Clamp(percent, 0, 100);
        PlayerPrefs.SetInt(parameter, percent);
        ApplyVolume(parameter, percent);
    }

    private void ApplyVolume(string parameter, int percent)
    {
        if (mixer == null)
            return;

        // O mixer trabalha em decibéis: 100% = 0 dB, 50% ≈ -6 dB, 0% = -80 dB (mudo)
        float decibels = percent <= 0 ? MinDecibels : 20f * Mathf.Log10(percent / 100f);

        if (!mixer.SetFloat(parameter, decibels))
            Debug.LogWarning($"[AudioManager] Parameter '{parameter}' is not exposed in MainMixer.");
    }

    public void Play(SoundData sound)
    {
        if (sound == null)
        {
            Debug.LogWarning("[AudioManager] Play called without SoundData.");
            return;
        }

        AudioClip clip = sound.GetRandomClip();
        if (clip == null)
        {
            Debug.LogWarning($"[AudioManager] '{sound.name}' has no clips.", sound);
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
