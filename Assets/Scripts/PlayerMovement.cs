using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    [Header("Jump forgiveness")]
    public float coyoteTime = 0.12f;
    public float jumpBufferTime = 0.15f;
    [Header("Damage knockback")]
    [Min(0f)] public float knockbackHorizontalSpeed = 2f;
    [Min(0f)] public float knockbackVerticalSpeed = 0.5f;
    [Min(0f)] public float knockbackDuration = 0.12f;
    private Rigidbody2D rb;
    private float horizontalInput;
    private float lastGroundedTime = float.NegativeInfinity;
    private float lastJumpPressedTime = float.NegativeInfinity;
    private float ignoreGroundUntil;
    private float knockbackUntil;
    private float knockbackVelocityX;
    private readonly RaycastHit2D[] groundHits = new RaycastHit2D[12];
    public int JumpCount { get; private set; }
    private bool wasGrounded;
    private PhysicsMaterial2D movementMaterial;
    public bool IsGrounded { get; private set; }
    public bool HasHorizontalInput => horizontalInput != 0f;
    public bool IsMovingHorizontally => HasHorizontalInput && Mathf.Abs(rb.linearVelocity.x) > 0.01f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Sideways input must not create wall friction that cancels gravity.
        movementMaterial = new PhysicsMaterial2D("Player frictionless movement")
        {
            friction = 0f,
            frictionCombine = PhysicsMaterialCombine2D.Multiply,
            bounciness = 0f
        };
        rb.sharedMaterial = movementMaterial;
        foreach (var collider in GetComponents<Collider2D>())
            collider.sharedMaterial = movementMaterial;
    }

    void Update()
    {
        if (Time.timeScale <= 0f) return;
        horizontalInput = Input.GetAxisRaw("Horizontal");
        if (horizontalInput != 0f)
            transform.localScale = new Vector3(Mathf.Sign(horizontalInput), 1f, 1f);
        if (Input.GetButtonDown("Jump")) lastJumpPressedTime = Time.time;
    }

    void FixedUpdate()
    {
        var filter = new ContactFilter2D();
        filter.useTriggers = false;
        int count = rb.Cast(Vector2.down, filter, groundHits, 0.06f);
        IsGrounded = false;
        if (Time.time >= ignoreGroundUntil && rb.linearVelocity.y <= 0.1f)
        {
            for (int i = 0; i < count; i++)
            {
                if (groundHits[i].normal.y > 0.5f && groundHits[i].collider.CompareTag("Ground"))
                {
                    lastGroundedTime = Time.time;
                    IsGrounded = true;
                    break;
                }
            }
        }
        if (IsGrounded && !wasGrounded && rb.linearVelocity.y > -20f) GameAudio.Play(GameSound.Land);
        wasGrounded = IsGrounded;
        float velocityX = Time.time < knockbackUntil && knockbackHorizontalSpeed > 0f
            ? knockbackVelocityX : horizontalInput * moveSpeed;
        rb.linearVelocity = new Vector2(velocityX, rb.linearVelocity.y);
        bool bufferedJump = Time.time - lastJumpPressedTime <= jumpBufferTime;
        bool canJump = Time.time - lastGroundedTime <= coyoteTime;
        if (bufferedJump && canJump)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            IsGrounded = false;
            JumpCount++;
            GameAudio.Play(GameSound.Jump);
            lastJumpPressedTime = float.NegativeInfinity;
            lastGroundedTime = float.NegativeInfinity;
            ignoreGroundUntil = Time.time + 0.1f;
        }
    }

    public void ApplyDamageKnockback(float direction)
    {
        if (direction == 0f || knockbackDuration <= 0f || !enabled) return;

        var velocity = rb.linearVelocity;
        knockbackUntil = Time.time + knockbackDuration;
        knockbackVelocityX = direction * knockbackHorizontalSpeed;
        if (knockbackHorizontalSpeed > 0f)
            velocity.x = knockbackVelocityX;
        velocity.y += knockbackVerticalSpeed;
        rb.linearVelocity = velocity;
    }

    public void ResetAfterRespawn()
    {
        IsGrounded = false;
        knockbackUntil = 0f;
        horizontalInput = 0f;
        lastJumpPressedTime = float.NegativeInfinity;
        lastGroundedTime = float.NegativeInfinity;
        ignoreGroundUntil = Time.time + 0.1f;
    }

    void OnDestroy()
    {
        if (movementMaterial != null) Destroy(movementMaterial);
    }
}
