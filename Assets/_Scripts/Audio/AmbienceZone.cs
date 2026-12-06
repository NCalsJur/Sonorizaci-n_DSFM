using UnityEngine;

public sealed class AmbienceZone : MonoBehaviour
{
    [SerializeField] private string soundId;
    [SerializeField] private Vector2 size = Vector2.one;

    public string SoundId => soundId;

    public bool Contains(Vector3 position)
    {
        Vector3 local = transform.InverseTransformPoint(position);
        return Mathf.Abs(local.x) <= size.x * 0.5f && Mathf.Abs(local.y) <= size.y * 0.5f;
    }

    private void OnDrawGizmosSelected()
    {
        var oldMatrix = Gizmos.matrix;
        var oldColor = Gizmos.color;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0.35f, 0.85f, 1f);
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(size.x, size.y, 0.05f));
        Gizmos.matrix = oldMatrix;
        Gizmos.color = oldColor;
    }
}
