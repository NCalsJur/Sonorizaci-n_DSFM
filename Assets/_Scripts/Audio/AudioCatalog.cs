using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Audio/Catálogo de sonidos")]
public sealed class AudioCatalog : ScriptableObject
{
    [SerializeField] private AudioClipElement[] sounds;
    private Dictionary<string, AudioClipParams> byId;

    public bool TryGet(string id, out AudioClipParams parameters)
    {
        byId ??= CreateIndex();
        return byId.TryGetValue(id ?? string.Empty, out parameters);
    }

    private Dictionary<string, AudioClipParams> CreateIndex()
    {
        var index = new Dictionary<string, AudioClipParams>(StringComparer.Ordinal);
        foreach (var sound in sounds ?? Array.Empty<AudioClipElement>())
        {
            if (string.IsNullOrWhiteSpace(sound.id) || sound.clipParams == null)
                continue;

            if (!index.TryAdd(sound.id, sound.clipParams))
                Debug.LogWarning($"ID de audio duplicado: {sound.id}", this);
        }
        return index;
    }

    private void OnValidate() => byId = null;
    private void OnDisable() => byId = null;
}

[Serializable]
public sealed class AudioClipElement
{
    public string id;
    public AudioClipParams clipParams;
}

[Serializable]
public sealed class AudioClipParams
{
    public AudioClip[] clips;
    [Range(0f, 1f)] public float volume = 1f;
    [Range(0.1f, 3f)] public float pitch = 1f;
    [Min(0f)] public float randomRangePitch;

    public AudioClip ChooseClip()
    {
        if (clips == null || clips.Length == 0)
            return null;

        int first = UnityEngine.Random.Range(0, clips.Length);
        for (int i = 0; i < clips.Length; i++)
        {
            AudioClip clip = clips[(first + i) % clips.Length];
            if (clip != null)
                return clip;
        }
        return null;
    }

    public float ChoosePitch()
    {
        float offset = UnityEngine.Random.Range(-randomRangePitch, randomRangePitch);
        return Mathf.Clamp(pitch + offset, 0.1f, 3f);
    }
}
