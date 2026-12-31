using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "NewSound", menuName = "Game/Audio/Sound Data")]
public class SoundData : ScriptableObject
{
    [SerializeField] private AudioClip[] clips;
    [SerializeField, Range(0f, 1f)] private float volume = 1f;
    [SerializeField, Range(0f, 0.3f)] private float pitchVariation = 0f;
    [SerializeField] private AudioMixerGroup outputGroup; // opcional
    [Tooltip("Segundos mínimos entre dois toques deste mesmo som. 0 = sem limite")]
    [SerializeField, Min(0f)] private float minInterval = 0f;

    public AudioClip[] Clips => clips;
    public float Volume => volume;
    public float PitchVariation => pitchVariation;
    public AudioMixerGroup OutputGroup => outputGroup;
    public float MinInterval => minInterval;

    public AudioClip GetRandomClip()
    {
        if (clips == null || clips.Length == 0)
            return null;

        return clips[Random.Range(0, clips.Length)];
    }

    public float GetRandomPitch()
    {
        return 1f + Random.Range(-pitchVariation, pitchVariation);
    }

    // Clique com o botão direito no asset (ou nos três pontos do Inspector) para testar
    [ContextMenu("Play Sound")]
    private void PlaySound()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning($"[SoundData] Enter Play Mode to play '{name}'.", this);
            return;
        }

        AudioManager.Instance.Play(this);
    }
}
