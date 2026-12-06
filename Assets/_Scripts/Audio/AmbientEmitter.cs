using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public sealed class AmbientEmitter : MonoBehaviour
{
    [SerializeField] private string soundId;
    [SerializeField] private bool loop = true;
    [SerializeField, Range(0f, 1f)] private float gain = 1f;
    [SerializeField] private Vector2 pauseBetweenSounds = new Vector2(3f, 7f);

    private AudioSource source;
    private Coroutine playback;

    private void Awake() => source = GetComponent<AudioSource>();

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
            audioPlayer.PlayOnSource(source, soundId, true, gain);
            yield break;
        }

        while (true)
        {
            float wait = Random.Range(pauseBetweenSounds.x, pauseBetweenSounds.y);
            yield return new WaitForSeconds(Mathf.Max(0.1f, wait));
            if (!source.isPlaying)
                audioPlayer.PlayOnSource(source, soundId, false, gain);
        }
    }
}
