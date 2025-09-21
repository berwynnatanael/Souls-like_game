using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 1f;
    public float jumpForce = 3f;
    public int maxJumpCount = 2;

    private Vector2 movement;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    private int jumpCount = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");

        // Check if moving left or right
        bool isRunning = horizontalInput != 0;
        animator.SetBool("IsRunning", isRunning);

        // Move player horizontally
        transform.Translate(new Vector3(horizontalInput * speed * Time.deltaTime, 0f, 0f));
        SpriteFlip(horizontalInput);

        // Jump input: allow jump if jumpCount < maxJumpCount
        if (Input.GetKeyDown(KeyCode.Space) && jumpCount < maxJumpCount)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);  // Reset vertical velocity for consistent jump
            rb.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);

            jumpCount++;
            animator.SetBool("IsJumping", true);
        }
    }

    private void SpriteFlip(float horizontalInput)
    {
        if (horizontalInput < 0)
            spriteRenderer.flipX = true;
        else if (horizontalInput > 0)
            spriteRenderer.flipX = false;
        // Do nothing if horizontalInput == 0
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        jumpCount = 0;
        animator.SetBool("IsJumping", false);
    }

    private void HandleMovement()
    {
        float input = Input.GetAxis("Horizontal");
        movement.x = input * speed * Time.deltaTime;
        transform.Translate(movement);
        if (input != 0)
        {
            animator.SetBool("isRunning", true);
        }
        else
        {
            animator.SetBool("isRunning", false);
        }

    }
}
