using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public sealed class FallRespawnTrigger : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (spawnPoint == null)
            return;

        var player = other.GetComponentInParent<PlayerController>();
        if (player != null)
            player.DieAndRespawn(spawnPoint.position);
    }
}
