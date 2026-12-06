using System.Collections;
using UnityEngine;
using VolumetricAudio;

[RequireComponent(typeof(AudioSource))]
public sealed class AmbientEmitter : MonoBehaviour
{
    [SerializeField] private string soundId;
    [SerializeField] private bool loop = true;
    [SerializeField, Range(0f, 1f)] private float gain = 1f;
    [SerializeField] private Vector2 pauseBetweenSounds = new Vector2(3f, 7f);

    private AudioSource source;
    private VA_AudioSource volumetric;
    private Coroutine playback;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        volumetric = GetComponent<VA_AudioSource>();
    }

    private void OnEnable() => playback = StartCoroutine(Play());

    private void OnDisable()
    {
        if (playback != null)
            StopCoroutine(playback);
        source.Stop();
    }

    private IEnumerator Play()
    {
        var audioPlayer = FindFirstObjectByType<AudioConfiguration>();
        if (audioPlayer == null)
            yield break;

        if (loop)
        {
            PlaySound(audioPlayer, true);
            yield break;
        }

        while (true)
        {
            float wait = Random.Range(pauseBetweenSounds.x, pauseBetweenSounds.y);
            yield return new WaitForSeconds(Mathf.Max(0.1f, wait));
            if (!source.isPlaying)
                PlaySound(audioPlayer, false);
        }
    }

    private void PlaySound(AudioConfiguration audioPlayer, bool repeat)
    {
        if (audioPlayer.PlayOnSource(source, soundId, repeat, gain) && volumetric != null && volumetric.Volume)
            volumetric.BaseVolume = source.volume;
    }
}
