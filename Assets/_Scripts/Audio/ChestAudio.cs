using UnityEngine;

public sealed class ChestAudio : MonoBehaviour
{
    private AudioConfiguration audioPlayer;

    private void Start() => audioPlayer = FindFirstObjectByType<AudioConfiguration>();

    // Los dos eventos de la animación marcan el cerrojo y el movimiento de la tapa.
    public void PlayChestSound(string soundId)
    {
        if (audioPlayer != null)
            audioPlayer.PlayClipAt(soundId, transform.position);
    }
}
