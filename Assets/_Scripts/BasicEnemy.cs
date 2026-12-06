using UnityEngine;

public class BasicEnemy : MonoBehaviour
{
    [SerializeField] private int Health = 5;
    [SerializeField] private float attackRadius = 2f;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private Animator enemyAnimator;
    [SerializeField] private string attackSoundId = "enemy_attack";
    [SerializeField] private string hurtSoundId = "enemy_hurt";
    [SerializeField] private string deathSoundId = "enemy_die";
    [SerializeField] private string idleSoundId = "enemy_breath";

    private static readonly int Attacking = Animator.StringToHash("isAttaking");
    private static readonly int Hurt = Animator.StringToHash("Hurt");
    private static readonly int Dead = Animator.StringToHash("Die");
    private AudioConfiguration audioPlayer;
    private ContactFilter2D obstacles;
    private readonly RaycastHit2D[] obstacleHit = new RaycastHit2D[1];
    private bool dying;
    private float nextIdleSound;

    private void Start()
    {
        audioPlayer = FindFirstObjectByType<AudioConfiguration>();
        obstacles.SetLayerMask(LayerMask.GetMask("Default", "Ground"));
        obstacles.useTriggers = false;
        ScheduleIdleSound();
    }

    private void Update()
    {
        if (dying || Time.timeScale == 0f)
            return;

        var target = FindTarget();
        enemyAnimator.SetBool(Attacking, target != null);
        if (target == null && Time.time >= nextIdleSound)
        {
            PlaySound(idleSoundId);
            ScheduleIdleSound();
        }
    }

    // Llamado en el fotograma de impacto de Attack.anim.
    public void AttackImpact()
    {
        if (dying)
            return;

        PlaySound(attackSoundId);
        var target = FindTarget();
        if (target == null)
            return;

        Vector2 start = (Vector2)transform.position + Vector2.up * 0.35f;
        Vector2 end = target.GetComponent<Collider2D>().bounds.center;
        if (Physics2D.Linecast(start, end, obstacles, obstacleHit) == 0)
            target.ReceiveHit();
    }

    public void getDamage(int damage = 1)
    {
        if (dying || damage <= 0)
            return;

        Health -= damage;
        if (Health > 0)
        {
            PlaySound(hurtSoundId);
            enemyAnimator.SetTrigger(Hurt);
            return;
        }

        dying = true;
        PlaySound(deathSoundId);
        enemyAnimator.SetBool(Attacking, false);
        enemyAnimator.ResetTrigger(Hurt);
        enemyAnimator.SetTrigger(Dead);
        GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject, 1.25f);
    }

    public void FinishDeath()
    {
        if (dying)
            Destroy(gameObject);
    }

    private PlayerController FindTarget()
    {
        var hit = Physics2D.OverlapCircle(transform.position, attackRadius, playerLayer);
        return hit != null ? hit.GetComponentInParent<PlayerController>() : null;
    }

    private void ScheduleIdleSound() => nextIdleSound = Time.time + Random.Range(4f, 8f);

    private void PlaySound(string id)
    {
        if (audioPlayer != null)
            audioPlayer.PlayClipAt(id, transform.position);
    }
}
