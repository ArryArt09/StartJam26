using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour, IDamagable
{
    // Components of the slime
    private Rigidbody2D rb;
    private BoxCollider2D coll;

    // Just to check for layers
    public LayerMask groundLayers;
    
    // Stats
    [SerializeField] private float enemyHealth = 60f;
    [SerializeField] private float enemyDamage = 10f;

    [SerializeField] private Vector2 jumpForce = new Vector2(3f, 7f);
    [SerializeField] private float timeBetweenBounces = 1.2f;
    private float currentHealth;

    // Checks
    private float bounceTimer;
    private int direction = 1; // 1 for right, -1 for left
    private bool isGrounded;

    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    public bool HasTakenDamage { get; set; }

    private void Start()
    {
        currentHealth = enemyHealth;
        rb = GetComponent<Rigidbody2D>();
        coll = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        // Check if the slime is touching the ground
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded && rb.velocity.y <= 0.1f)
        {
            // Stop horizontal sliding on the ground
            rb.velocity = new Vector2(0f, rb.velocity.y);

            bounceTimer -= Time.deltaTime;
            if (bounceTimer <= 0f)
            {
                Bounce();
                bounceTimer = timeBetweenBounces;
            }
        }
    }
    private void Bounce()
    {
        rb.velocity = new Vector2(jumpForce.x * direction, jumpForce.y);
    }
    public void FlipDirection()
    {
        direction *= -1;
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        transform.localScale = scale;
    }

    public void Damage(float damageAmount)
    {
        if (HasTakenDamage)
        {
            Debug.Log("Ouch!");
        }
        HasTakenDamage = true;

        currentHealth -= damageAmount;

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Aww man I died :(");
        Destroy(gameObject);
    }

    bool IsGrounded()
    {
        return Physics2D.BoxCast(coll.bounds.center, coll.bounds.size, 0f, Vector2.down, 0.1f, groundLayers);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        PlayerHealth playerHealth =
            collision.collider.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(enemyDamage);
        }
    }
}
