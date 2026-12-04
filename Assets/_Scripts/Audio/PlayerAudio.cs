using UnityEngine;

// El receptor del evento de animación vive junto al Animator de Sprite.
[RequireComponent(typeof(Animator))]
public sealed class PlayerAudio : MonoBehaviour
{
    [SerializeField] private FootstepSurfaceMap surfaces;
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private string jumpSoundId = "player_jump";
    [SerializeField] private string doubleJumpSoundId = "player_double_jump";

    private readonly RaycastHit2D[] groundHit = new RaycastHit2D[1];
    private PlayerController player;
    private Collider2D body;
    private AudioConfiguration audioPlayer;

    private void Awake()
    {
        player = GetComponentInParent<PlayerController>();
        body = player.GetComponent<Collider2D>();
    }

    private void OnEnable() => player.Jumped += OnJump;
    private void OnDisable() => player.Jumped -= OnJump;

    private void Start() => audioPlayer = FindFirstObjectByType<AudioConfiguration>();

    private void OnJump()
    {
        if (audioPlayer != null)
            audioPlayer.PlayClip(player.LastJumpWasDouble ? doubleJumpSoundId : jumpSoundId);
    }

    public void PlayFootstep()
    {
        if (audioPlayer == null || surfaces == null || !player.IsGrounded || Mathf.Abs(player.FrameInput.x) < 0.1f)
            return;

        Bounds bounds = body.bounds;
        Vector2 origin = new Vector2(bounds.center.x, bounds.min.y + 0.15f);
        var filter = new ContactFilter2D { useTriggers = false };
        filter.SetLayerMask(groundLayers);
        if (Physics2D.Raycast(origin, Vector2.down, filter, groundHit, 0.35f) > 0)
            audioPlayer.PlayClip(surfaces.GetSoundId(groundHit[0]));
    }
}
