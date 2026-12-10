
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [HideInInspector] public int maxHealth;

    [Header("Knockback")]
    [HideInInspector] public float knockbackForce;
    [HideInInspector] public float knockbackUpForce;

    [Header("Animation")]
    [HideInInspector] public float hitDuration;

    [Header("Events")]
    public UnityEvent<int> onHealthChanged;
    public UnityEvent onPlayerDied;

    public int CurrentHealth { get; private set; }
    public bool IsDead { get; private set; }
    public bool IsTakingHit { get; private set; }

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private PlayerMovement movement;

    void Awake()
    {
        LevelSession.ActiveData.Apply(this);
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        movement = GetComponent<PlayerMovement>();

        CurrentHealth = maxHealth;
    }

    void Start()
    {
        onHealthChanged?.Invoke(CurrentHealth);
    }

    /// <summary>Restores health (rewarded ad bonus). Returns false when dead or already full.</summary>
    public bool Heal(int amount)
    {
        if (IsDead || amount <= 0 || CurrentHealth >= maxHealth)
            return false;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
        onHealthChanged?.Invoke(CurrentHealth);
        return true;
    }

    public void TakeDamage(int damage)
    {
        // Default: knock away from facing direction
        float direction = spriteRenderer.flipX ? 1f : -1f;
        ApplyDamage(damage, direction);
    }

    public void TakeDamage(int damage, Vector2 attackerPosition)
    {
        // Knock away from the attacker
        float direction =
            transform.position.x >= attackerPosition.x ? 1f : -1f;

        ApplyDamage(damage, direction);
    }

    private void ApplyDamage(int damage, float direction)
    {
        if (IsDead || IsTakingHit || damage <= 0)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
        GetComponent<HitFlash>()?.Play();
        onHealthChanged?.Invoke(CurrentHealth);

        if (CurrentHealth == 0)
        {
            IsDead = true;
            AudioManager.Play(SoundEvent.Death);
            StartCoroutine(DeathRoutine(direction));
        }
        else
        {
            AudioManager.Play(SoundEvent.Hit);
            StartCoroutine(HitRoutine(direction));
        }
    }

    private void ApplyKnockback(float direction)
    {
#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = new Vector2(
            direction * knockbackForce,
            knockbackUpForce
        );
#else
        rb.velocity = new Vector2(
            direction * knockbackForce,
            knockbackUpForce
        );
#endif
    }

    private bool IsGrounded()
    {
        if (movement == null || movement.groundCheck == null)
            return false;

        return Physics2D.OverlapCircle(
            movement.groundCheck.position,
            movement.groundCheckRadius,
            movement.groundLayer
        );
    }

    // Ends when the player lands on the ground layer, OR comes to rest on something else
    // (an enemy, a dead enemy, a barrel), OR after a safety timeout. Without the last two the
    // player could stay in IsTakingHit forever after being blown onto an enemy and never move again.
    private IEnumerator WaitForLanding(float maxSeconds = 1.5f)
    {
        bool hasLeftGround = false;
        float elapsed = 0f;
        int restingSteps = 0;

        while (elapsed < maxSeconds)
        {
            yield return new WaitForFixedUpdate();
            elapsed += Time.fixedDeltaTime;

            bool grounded = IsGrounded();

            if (!grounded)
                hasLeftGround = true;

            if (hasLeftGround && grounded)
                break;

#if UNITY_6000_0_OR_NEWER
            float verticalSpeed = rb.linearVelocity.y;
#else
            float verticalSpeed = rb.velocity.y;
#endif
            // Standing still on a non-ground collider for a few physics steps counts as landed.
            restingSteps = elapsed > 0.2f && Mathf.Abs(verticalSpeed) < 0.05f ? restingSteps + 1 : 0;
            if (restingSteps >= 5)
                break;
        }
    }

    private IEnumerator HitRoutine(float direction)
{
    IsTakingHit = true;

    animator.Play("Hit", 0, 0f);

    yield return new WaitForFixedUpdate();
    ApplyKnockback(direction);

    yield return WaitForLanding();

    yield return new WaitForSeconds(hitDuration);

    animator.Play("Player_Idle", 0, 0f);
    IsTakingHit = false;
}

    private IEnumerator DeathRoutine(float direction)
{
    IsTakingHit = true;

    animator.Play("DeadHit", 0, 0f);

    yield return new WaitForFixedUpdate();
    ApplyKnockback(direction);

    yield return WaitForLanding();

#if UNITY_6000_0_OR_NEWER
    rb.linearVelocity = Vector2.zero;
#else
    rb.velocity = Vector2.zero;
#endif

    animator.Play("DeadGround", 0, 0f);

    if (movement != null)
        movement.enabled = false;

    onPlayerDied?.Invoke();
}
}
