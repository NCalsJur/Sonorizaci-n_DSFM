using UnityEngine;

[RequireComponent(typeof(AudioConfiguration))]
public sealed class AmbienceDirector : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private AmbienceZone[] zonesByPriority;
    [SerializeField] private AmbienceZone spatialCaveZone;
    [SerializeField] private string defaultSoundId = "ambience_start";

    private AudioConfiguration audioPlayer;
    private string currentId;

    private void Awake() => audioPlayer = GetComponent<AudioConfiguration>();

    private void LateUpdate()
    {
        if (player == null)
            return;

        string id = defaultSoundId;
        AmbienceZone activeZone = null;
        foreach (var zone in zonesByPriority)
        {
            if (zone != null && zone.isActiveAndEnabled && zone.Contains(player.transform.position))
            {
                id = zone.SoundId;
                activeZone = zone;
                break;
            }
        }

        if (id == currentId)
            return;

        if (activeZone != null && activeZone == spatialCaveZone)
            audioPlayer.FadeOutAmbience();
        else
            audioPlayer.PlayAmbience(id);
        currentId = id;
    }
}
