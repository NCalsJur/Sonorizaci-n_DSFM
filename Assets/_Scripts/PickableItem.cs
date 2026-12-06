using UnityEngine;

public class PickableItem : MonoBehaviour
{
    public int amount = 1;
    [SerializeField] private string soundId = "pickup";

    private bool collected;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collected)
            return;

        var player = collision.GetComponentInParent<PlayerController>();
        if (player == null)
            return;

        collected = true;
        player.addPickable(amount);
        var audioPlayer = FindFirstObjectByType<AudioConfiguration>();
        if (audioPlayer != null)
            audioPlayer.PlayClipAt(soundId, transform.position);
        Destroy(gameObject);
    }
}
