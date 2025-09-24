using UnityEngine;

public class PlayerMovement2 : MonoBehaviour
{
    // You can adjust these values in the Inspector
    [Header("Movement Settings")]
    public float speed = 5f;
    public float jumpForce = 10f;

    [Header("Attack Settings")]
    public KeyCode attackKey = KeyCode.J;

    [Header("Jumping Settings")]
    public int maxJumpCount = 2;

    // Private variables
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float horizontalInput;
    private int jumpCount = 0;

    void Start()
    {
        // Get references to components on the GameObject
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // --- READ INPUTS ---
        // Get horizontal input (-1 for left, 1 for right)
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // --- HANDLE JUMPING ---
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumpCount)
        {
            // Reset vertical velocity for a consistent jump height
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            // Apply jump force
            rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
            jumpCount++;
            // Tell the animator we are jumping
            animator.SetBool("isJumping", true);
        }

        // --- HANDLE ATTACKING ---
        if (Input.GetKeyDown(attackKey))
        {
            // Tell the animator to trigger the attack
            animator.SetTrigger("Attack");
        }

        // --- UPDATE ANIMATOR & SPRITE ---
        // Set the "IsRunning" boolean in the animator
        animator.SetBool("isRunning", horizontalInput != 0);
        
        // Flip the sprite direction
        SpriteFlip();
    }

    void FixedUpdate()
    {
        // Apply physics-based movement in FixedUpdate
        rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the player has landed on a surface from above
        if (collision.contacts[0].normal.y > 0.5)
        {
            // Reset jump count and tell animator we are no longer jumping
            jumpCount = 0;
            animator.SetBool("isJumping", false);
        }
    }

    private void SpriteFlip()
    {
        if (horizontalInput < 0)
        {
            spriteRenderer.flipX = true; // Flip left
        }
        else if (horizontalInput > 0)
        {
            spriteRenderer.flipX = false; // Flip right
        }
    }
}