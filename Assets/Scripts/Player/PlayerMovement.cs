
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [HideInInspector] public float moveSpeed;
    [HideInInspector] public float jumpForce;

    [Header("Ground Check")]
    public Transform groundCheck;
    [HideInInspector] public float groundCheckRadius;
    public LayerMask groundLayer;

    [Header("Landing Animation")]
    [HideInInspector] public float landingDuration;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private PlayerHealth playerHealth;

    private float horizontalInput;
    private bool isGrounded;
    private bool wasGrounded;
    private bool jumpRequested;
    private bool isLanding;
    private float landingTimer;
    private readonly ContactPoint2D[] contacts = new ContactPoint2D[8];

    void Awake()
    {
        LevelSession.ActiveData.Apply(this);
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerHealth = GetComponent<PlayerHealth>();
    }

    void Start()
    {
        CheckGround();
        wasGrounded = isGrounded;
    }

    void Update()
    {
        wasGrounded = isGrounded;
        CheckGround();

        // Block controls while damaged or dead
        if (playerHealth != null &&
            (playerHealth.IsTakingHit || playerHealth.IsDead))
        {
            horizontalInput = 0f;
            jumpRequested = false;
            isLanding = false;
            return;
        }

        // Keyboard + mobile movement
        float keyboardInput = Input.GetAxisRaw("Horizontal");

        float mobileInput = 0f;

        if (MobileButton.LeftHeld)
            mobileInput -= 1f;

        if (MobileButton.RightHeld)
            mobileInput += 1f;

        horizontalInput = Mathf.Clamp(
            keyboardInput + mobileInput, -1f, 1f
        );

        // Keyboard + mobile jump
        if ((Input.GetButtonDown("Jump") ||
             MobileButton.ConsumeJump()) &&
            isGrounded && !isLanding)
        {
            jumpRequested = true;
        }

        // Landing
        if (!wasGrounded && isGrounded &&
            !jumpRequested)
        {
            isLanding = true;
            landingTimer = landingDuration;
            animator.Play("Player_Ground", 0, 0f);
        }

        if (isLanding)
        {
            landingTimer -= Time.deltaTime;

            if (landingTimer <= 0f)
                isLanding = false;
        }

        // Flip character
        if (horizontalInput > 0.01f)
            spriteRenderer.flipX = false;
        else if (horizontalInput < -0.01f)
            spriteRenderer.flipX = true;

        // Animator parameters
        animator.SetFloat(
            "Speed",
            Mathf.Abs(horizontalInput)
        );

        animator.SetBool("IsGrounded", isGrounded);
        animator.SetBool("IsLanding", isLanding);
    }

    void FixedUpdate()
    {
        if (playerHealth != null &&
            (playerHealth.IsTakingHit || playerHealth.IsDead))
        {
            return;
        }

        float targetX = horizontalInput * moveSpeed;

        // In the air, pushing into a wall presses the player against it and friction
        // holds him there. Stop pushing into the wall so he slides down / falls normally.
        if (!isGrounded && Mathf.Abs(horizontalInput) > 0.01f &&
            IsTouchingWall(Mathf.Sign(horizontalInput)))
        {
            targetX = 0f;
        }

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = new Vector2(
            targetX,
            rb.linearVelocity.y
        );
#else
        rb.velocity = new Vector2(
            targetX,
            rb.velocity.y
        );
#endif

        if (jumpRequested)
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );
#else
            rb.velocity = new Vector2(
                rb.velocity.x,
                jumpForce
            );
#endif

            AudioManager.Play(SoundEvent.Jump);
            jumpRequested = false;
            isGrounded = false;
        }
    }

    // True when a contact's surface faces against the move direction (a wall on that side).
    bool IsTouchingWall(float direction)
    {
        int count = rb.GetContacts(contacts);

        for (int i = 0; i < count; i++)
        {
            if ((contacts[i].collider != null && contacts[i].collider.isTrigger) ||
                (contacts[i].otherCollider != null && contacts[i].otherCollider.isTrigger))
                continue;

            if (contacts[i].normal.x * direction < -0.7f)
                return true;
        }

        return false;
    }

    void CheckGround()
    {
        if (groundCheck == null)
        {
            isGrounded = false;
            return;
        }

        isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundCheckRadius
        );
    }
}
