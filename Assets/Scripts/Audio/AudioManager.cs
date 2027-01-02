using System.Collections.Generic;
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

    // Na luta, vários sons tocam juntos: com poucas fontes, um corta o outro
    private const int SourceCount = 16;
    private const float MinDecibels = -80f;
    private const float MusicFadeDuration = 1f;

    private AudioMixer mixer;
    private AudioSource[] sources;
    private int nextSource;

    // Último toque de cada som, em tempo sem escala, para o minInterval
    private readonly Dictionary<SoundData, float> lastPlayedAt = new Dictionary<SoundData, float>();

    // Fonte só da música, fora do rodízio dos efeitos
    private AudioSource musicSource;
    // O Update leva o volume até aqui; alvo 0 para a música ao chegar
    private float musicTargetVolume;
    private float musicFadeSpeed;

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

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.spatialBlend = 0f;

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

    // O fade usa o tempo real, para funcionar também com o jogo pausado
    private void Update()
    {
        if (!musicSource.isPlaying)
            return;

        if (musicSource.volume != musicTargetVolume)
        {
            musicSource.volume = Mathf.MoveTowards(musicSource.volume, musicTargetVolume,
                musicFadeSpeed * Time.unscaledDeltaTime);
        }

        if (musicTargetVolume <= 0f && musicSource.volume <= 0f)
            musicSource.Stop();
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

        // Tocou há pouco: ignora, para o mesmo som não se empilhar
        float now = Time.unscaledTime;
        if (sound.MinInterval > 0f && lastPlayedAt.TryGetValue(sound, out float lastTime)
            && now - lastTime < sound.MinInterval)
            return;

        lastPlayedAt[sound] = now;

        AudioSource source = GetSource();
        source.clip = clip;
        source.volume = sound.Volume;
        source.pitch = sound.GetRandomPitch();
        source.outputAudioMixerGroup = sound.OutputGroup;
        source.Play();
    }

    // Para campos opcionais: sem som ou sem AudioManager, não faz nada
    public static void TryPlay(SoundData sound)
    {
        if (sound == null || Instance == null)
            return;

        Instance.Play(sound);
    }

    // fadeInTime 0: começa direto no volume da música
    public void PlayMusic(SoundData music, float fadeInTime = 0f)
    {
        if (music == null)
        {
            Debug.LogWarning("[AudioManager] PlayMusic called without SoundData.");
            return;
        }

        AudioClip clip = music.GetRandomClip();
        if (clip == null)
        {
            Debug.LogWarning($"[AudioManager] '{music.name}' has no clips.", music);
            return;
        }

        // A mesma música já está tocando: só sobe do volume atual, sem recomeçar
        if (musicSource.isPlaying && musicSource.clip == clip)
        {
            FadeMusicTo(music.Volume, fadeInTime);
            return;
        }

        musicSource.clip = clip;
        musicSource.volume = fadeInTime > 0f ? 0f : music.Volume;
        musicSource.pitch = 1f;
        musicSource.outputAudioMixerGroup = music.OutputGroup;
        musicSource.Play();
        FadeMusicTo(music.Volume, fadeInTime);
    }

    // Leva o volume até o alvo em duration segundos; com 0, na hora
    private void FadeMusicTo(float targetVolume, float duration)
    {
        musicTargetVolume = targetVolume;

        if (duration <= 0f)
        {
            musicSource.volume = targetVolume;
            musicFadeSpeed = 0f;
            return;
        }

        musicFadeSpeed = Mathf.Abs(targetVolume - musicSource.volume) / duration;
    }

    // Abaixa a música até zero em MusicFadeDuration e depois para
    public void StopMusic()
    {
        if (!musicSource.isPlaying)
            return;

        // Também no meio do fade in: desce do volume atual
        FadeMusicTo(0f, MusicFadeDuration);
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
