using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Attack Settings")]
    public float detectionRange = 4f;   // how far the enemy can detect the player
    public float attackRange = 1.5f;    // how close before it attacks
    public int attackDamage = 10;
    public float attackCooldown = 2f;   // seconds between attacks

    [Header("References")]
    public Transform player;
    private Animator anim;
    private Rigidbody2D rb;

    private bool isAttacking = false;
    private bool isHit = false;
    private bool facingRight = true;
    private float nextAttackTime = 0f;

    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
        }
    }

    void Update()
    {
        if (player == null || isHit) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Enemy stays still, just reacts
        if (distanceToPlayer <= detectionRange)
        {
            FlipTowardsPlayer();

            if (distanceToPlayer <= attackRange)
            {
                TryAttack();
            }
        }
    }

    void TryAttack()
    {
        if (Time.time >= nextAttackTime && !isAttacking)
        {
            isAttacking = true;
            anim.SetTrigger("EnemyAttack");
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    // Called by animation event (on Attack clip)
    public void DealDamage()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        if (distanceToPlayer <= attackRange)
        {
            PlayerHealth playerHealth = player.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
            }
        }
    }

    // Called at end of Attack animation (animation event)
    public void EndAttack()
    {
        isAttacking = false;
    }

    public void PlayHitReaction()
    {
        StartCoroutine(HitReaction());
    }

    private System.Collections.IEnumerator HitReaction()
    {
        isHit = true;
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("EnemyAttacked");

        yield return new WaitForSeconds(0.4f); // adjust to your animation length
        isHit = false;
    }

    private void FlipTowardsPlayer()
    {
        if (player == null) return;

        if ((player.position.x > transform.position.x && !facingRight) ||
            (player.position.x < transform.position.x && facingRight))
        {
            facingRight = !facingRight;
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
}
