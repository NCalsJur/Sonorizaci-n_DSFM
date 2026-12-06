using System.Collections;
using UnityEngine;

public sealed class AudioConfiguration : MonoBehaviour
{
    [SerializeField] private AudioCatalog catalog;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource ambienceSource;
    [SerializeField] private AudioSource ambienceTransitionSource;
    [SerializeField] private AudioSource[] effectsSources;
    [SerializeField] private string initialMusicId;
    [SerializeField] private string initialAmbienceId;
    [SerializeField, Min(0f)] private float ambienceFadeSeconds = 1.2f;

    private int nextVoice;
    private string currentAmbienceId;
    private Coroutine ambienceFade;

    private void Start()
    {
        if (!string.IsNullOrEmpty(initialMusicId))
            PlayMusic(initialMusicId);
        if (!string.IsNullOrEmpty(initialAmbienceId))
            PlayAmbience(initialAmbienceId);
    }

    public void PlayClip(string audioId) => PlayEffect(audioId, null);

    public void PlayClipAt(string audioId, Vector3 position) => PlayEffect(audioId, position);

    private void PlayEffect(string audioId, Vector3? position)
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
            source.spatialBlend = position.HasValue ? 1f : 0f;
            if (position.HasValue)
            {
                source.transform.position = position.Value;
                source.rolloffMode = AudioRolloffMode.Linear;
                source.minDistance = 1.25f;
                source.maxDistance = 14f;
            }
            Play(source, settings, clip, false, 1f);
            return;
        }
    }

    public void PlayMusic(string audioId) => PlayOnSource(musicSource, audioId, true);

    public bool PlayOnSource(AudioSource source, string audioId, bool loop, float gain = 1f)
    {
        if (source == null || !TryResolve(audioId, out var settings, out var clip))
            return false;

        Play(source, settings, clip, loop, gain);
        return true;
    }

    public void PlayAmbience(string audioId)
    {
        if (ambienceSource == null || audioId == currentAmbienceId
            || !TryResolve(audioId, out var settings, out var clip))
            return;

        currentAmbienceId = audioId;
        if (ambienceFade != null)
        {
            StopCoroutine(ambienceFade);
            ambienceFade = null;
            if (ambienceTransitionSource != null)
            {
                if (ambienceTransitionSource.volume > ambienceSource.volume)
                    (ambienceSource, ambienceTransitionSource) = (ambienceTransitionSource, ambienceSource);
                ambienceTransitionSource.Stop();
            }
        }

        if (ambienceTransitionSource == null || ambienceFadeSeconds <= 0f)
        {
            Play(ambienceSource, settings, clip, true, 1f);
            return;
        }

        if (!ambienceSource.isPlaying)
        {
            Play(ambienceSource, settings, clip, true, 0f);
            ambienceFade = StartCoroutine(FadeAmbience(settings.volume, 0f, false));
            return;
        }

        Play(ambienceTransitionSource, settings, clip, true, 0f);
        ambienceFade = StartCoroutine(FadeAmbience(0f, settings.volume, true));
    }

    public void FadeOutAmbience()
    {
        if (currentAmbienceId == null)
            return;

        currentAmbienceId = null;
        if (ambienceFade != null)
            StopCoroutine(ambienceFade);

        if (ambienceFadeSeconds <= 0f)
        {
            ambienceSource.Stop();
            if (ambienceTransitionSource != null)
                ambienceTransitionSource.Stop();
            ambienceFade = null;
            return;
        }

        ambienceFade = StartCoroutine(FadeAmbience(0f, 0f, false));
    }

    private IEnumerator FadeAmbience(float mainTarget, float transitionTarget, bool swapSources)
    {
        float startVolume = ambienceSource.volume;
        float transitionVolume = ambienceTransitionSource != null ? ambienceTransitionSource.volume : 0f;
        float elapsed = 0f;
        while (elapsed < ambienceFadeSeconds)
        {
            yield return null;
            elapsed += Time.deltaTime;
            float blend = Mathf.Clamp01(elapsed / ambienceFadeSeconds);
            ambienceSource.volume = Mathf.Lerp(startVolume, mainTarget, blend);
            if (ambienceTransitionSource != null)
                ambienceTransitionSource.volume = Mathf.Lerp(transitionVolume, transitionTarget, blend);
        }

        if (mainTarget == 0f)
            ambienceSource.Stop();
        if (transitionTarget == 0f && ambienceTransitionSource != null)
            ambienceTransitionSource.Stop();
        if (swapSources)
            (ambienceSource, ambienceTransitionSource) = (ambienceTransitionSource, ambienceSource);
        ambienceFade = null;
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

    private static void Play(AudioSource source, AudioClipParams settings, AudioClip clip, bool loop, float gain)
    {
        source.clip = clip;
        source.volume = Mathf.Clamp01(settings.volume * gain);
        source.pitch = settings.ChoosePitch();
        source.loop = loop;
        source.Play();
    }
}
