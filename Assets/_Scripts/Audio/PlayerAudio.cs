using UnityEngine;

// El receptor del evento de animación vive junto al Animator de Sprite.
[RequireComponent(typeof(Animator))]
public sealed class PlayerAudio : MonoBehaviour
{
    [SerializeField] private FootstepSurfaceMap surfaces;
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private string jumpSoundId = "player_jump";
    [SerializeField] private string doubleJumpSoundId = "player_double_jump";
    [SerializeField] private string attackSoundId = "player_attack";
    [SerializeField] private string landSoundId = "player_land";
    [SerializeField] private string dashSoundId = "player_dash";
    [SerializeField] private string rollSoundId = "player_roll";
    [SerializeField] private string hurtSoundId = "player_hurt";

    [SerializeField, Min(0f)] private float minimumLandingImpact = 3f;

    private readonly RaycastHit2D[] groundHit = new RaycastHit2D[1];
    private PlayerController player;
    private Collider2D body;
    private AudioConfiguration audioPlayer;

    private void Awake()
    {
        player = GetComponentInParent<PlayerController>();
        body = player.GetComponent<Collider2D>();
    }

    private void OnEnable()
    {
        player.Jumped += OnJump;
        player.GroundedChanged += OnGroundedChanged;
        player.Attacked += OnAttack;
        player.Dashed += OnDash;
        player.HitReceived += OnHurt;
    }

    private void OnDisable()
    {
        player.Jumped -= OnJump;
        player.GroundedChanged -= OnGroundedChanged;
        player.Attacked -= OnAttack;
        player.Dashed -= OnDash;
        player.HitReceived -= OnHurt;
    }

    private void Start() => audioPlayer = FindFirstObjectByType<AudioConfiguration>();

    private void OnJump()
    {
        if (audioPlayer != null)
            audioPlayer.PlayClip(player.LastJumpWasDouble ? doubleJumpSoundId : jumpSoundId);
    }

    private void OnGroundedChanged(bool grounded, float impact)
    {
        if (grounded && impact >= minimumLandingImpact)
            Play(landSoundId);
    }

    private void OnAttack() => Play(attackSoundId);
    private void OnDash() => Play(player.IsOnGround ? rollSoundId : dashSoundId);
    private void OnHurt() => Play(hurtSoundId);

    private void Play(string soundId)
    {
        if (audioPlayer != null)
            audioPlayer.PlayClip(soundId);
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
