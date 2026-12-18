using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.12f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float horizontalInput;
    private bool jumpRequested;
    private bool canJump = true;
    private bool leftGroundSinceJump;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rb.freezeRotation = true;
        SessionHud.Ensure();
    }

    void Start()
    {
        if (GameSaveManager.TryGetSavedPosition(out Vector2 savedPosition))
        {
            rb.position = savedPosition;
            transform.position = savedPosition;
        }
    }

    void Update()
    {
        if (GameplayLocks.Blocked)
        {
            horizontalInput = 0f;
            jumpRequested = false;
            if (animator != null) animator.SetBool("isMoving", false);
            return;
        }

        horizontalInput = GameplayInput.MoveAxis();

        bool isGrounded = IsGrounded();

        if (!isGrounded)
        {
            leftGroundSinceJump = true;
        }
        else if (leftGroundSinceJump && rb.linearVelocity.y <= 0.05f)
        {
            canJump = true;
        }

        if (GameplayInput.JumpPressed() &&
            isGrounded &&
            canJump &&
            !jumpRequested)
        {
            jumpRequested = true;
            canJump = false;
            leftGroundSinceJump = false;
        }

        if (spriteRenderer != null)
        {
            if (horizontalInput < 0)
                spriteRenderer.flipX = true;

            if (horizontalInput > 0)
                spriteRenderer.flipX = false;
        }

        if (animator != null)
        {
            animator.SetBool("isMoving", Mathf.Abs(horizontalInput) > 0.01f);
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(
            horizontalInput * moveSpeed,
            rb.linearVelocity.y
        );

        if (jumpRequested)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            jumpRequested = false;
        }
    }

    void OnApplicationPause(bool paused)
    {
        if (paused) GameSaveManager.SaveSession(transform);
    }

    void OnApplicationQuit()
    {
        GameSaveManager.SaveSession(transform);
    }

    bool IsGrounded()
    {
        if (groundCheck == null)
            return false;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );

        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D hit = hits[i];
            if (hit == null || hit.isTrigger) continue;
            if (hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
            return true;
        }

        return false;
    }
}
