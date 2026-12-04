using UnityEngine;

public sealed class AudioConfiguration : MonoBehaviour
{
    [SerializeField] private AudioCatalog catalog;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource ambienceSource;
    [SerializeField] private AudioSource[] effectsSources;
    [SerializeField] private string initialMusicId;
    [SerializeField] private string initialAmbienceId;

    private int nextVoice;

    private void Start()
    {
        if (!string.IsNullOrEmpty(initialMusicId))
            PlayMusic(initialMusicId);
        if (!string.IsNullOrEmpty(initialAmbienceId))
            PlayAmbience(initialAmbienceId);
    }

    public void PlayClip(string audioId)
    {
        if (!TryResolve(audioId, out var settings, out var clip) || effectsSources == null)
            return;

        // Cada voz conserva su volumen y pitch aunque coincidan varios efectos.
        for (int i = 0; i < effectsSources.Length; i++)
        {
            int index = (nextVoice + i) % effectsSources.Length;
            AudioSource source = effectsSources[index];
            if (source == null || source.isPlaying)
                continue;

            nextVoice = (index + 1) % effectsSources.Length;
            Play(source, settings, clip, false);
            return;
        }
    }

    public void PlayMusic(string audioId) => PlayLoop(musicSource, audioId);
    public void PlayAmbience(string audioId) => PlayLoop(ambienceSource, audioId);

    private void PlayLoop(AudioSource source, string audioId)
    {
        if (source != null && TryResolve(audioId, out var settings, out var clip))
            Play(source, settings, clip, true);
    }

    private bool TryResolve(string audioId, out AudioClipParams settings, out AudioClip clip)
    {
        settings = null;
        clip = null;
        if (catalog != null && catalog.TryGet(audioId, out settings))
            clip = settings.ChooseClip();

        if (clip != null)
            return true;

        Debug.LogWarning($"No hay un clip de audio configurado para '{audioId}'.", this);
        return false;
    }

    private static void Play(AudioSource source, AudioClipParams settings, AudioClip clip, bool loop)
    {
        source.clip = clip;
        source.volume = settings.volume;
        source.pitch = settings.ChoosePitch();
        source.loop = loop;
        source.Play();
    }
}
