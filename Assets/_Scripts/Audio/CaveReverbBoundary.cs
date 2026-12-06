using UnityEngine;

[RequireComponent(typeof(AudioReverbZone))]
public sealed class CaveReverbBoundary : MonoBehaviour
{
    [SerializeField] private AmbienceZone caveBounds;
    [SerializeField] private AudioListener listener;

    private AudioReverbZone reverb;

    private void Awake() => reverb = GetComponent<AudioReverbZone>();
    private void OnEnable() => Refresh();
    private void LateUpdate() => Refresh();

    private void OnDisable()
    {
        if (reverb != null)
            reverb.enabled = false;
    }

    private void Refresh()
    {
        // El radio da la transición acústica. El límite de la cueva evita que
        // el radio se extienda a un pasillo cercano al otro lado de la roca.
        bool isInside = caveBounds != null && caveBounds.isActiveAndEnabled
            && listener != null && listener.isActiveAndEnabled
            && caveBounds.Contains(listener.transform.position);
        if (reverb.enabled != isInside)
            reverb.enabled = isInside;
    }
}
