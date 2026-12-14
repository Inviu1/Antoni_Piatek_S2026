
using UnityEngine;
using System.Collections;


public class SlimeEnemy : MonoBehaviour
{
    [Header("Player Detection")]
    public Transform player;
    public float detectionRange = 5f;
    private bool playerDetected = false;
    private float distance;

    [Header("Appearance")]
    private bool isFacingRight = true;
    public SpriteRenderer slimeRenderer;
    public Color normalColor = Color.green;
    public Color alertColor = Color.red;

    [Header("Physics")]
    public Rigidbody2D rb;
    public float hopForce = 5f;
    public float horizontalHopForce = 2f;
    public float hopInterval = 2f;

    [Header("Ground Check")]
    public float groundCheckDistance = 0.6f;
    public LayerMask groundLayer;

    [Header("Patrol")]
    public Transform leftPatrolPoint;
    public Transform rightPatrolPoint;
    public float turnBuffer = 1f;

    [Header("Chase")]
    public float chaseSpeed = 4f;
    private float chaseDirection = 0f;



    // 1 = right, -1 = left
    private int patrolDirection = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        slimeRenderer = GetComponent<SpriteRenderer>();

        StartCoroutine(Hop());
    }

    void Update()
    {
        // Check distance to player
        distance = Vector2.Distance(transform.position, player.position);

        if (distance <= detectionRange)
        {
            playerDetected = true;
            slimeRenderer.color = alertColor;

            chaseDirection = Mathf.Sign(player.position.x - transform.position.x);
            bool canMoveTowardPlayer = (chaseDirection > 0 && transform.position.x < player.position.x) || (chaseDirection < 0 && transform.position.x > player.position.x);

            // Face the player
            if (player.position.x > transform.position.x && !isFacingRight)
            {
                Flip();
            }
            else if (player.position.x < transform.position.x && isFacingRight)
            {
                Flip();
            }
        }
        else
        {
            playerDetected = false;
            slimeRenderer.color = normalColor;
        }

        // Patrol only when player is not detected
        if (!playerDetected)
        {
            CheckPatrolDirection();
        }
        float leftBoundary = leftPatrolPoint.position.x;
        float rightBoundary = rightPatrolPoint.position.x;

        if(transform.position.x < leftBoundary)
        {
            transform.position = new Vector3(leftBoundary, transform.position.y, transform.position.z);
       
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
        else if (transform.position.x > rightBoundary)
        {
            transform.position = new Vector3(rightBoundary, transform.position.y, transform.position.z);
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }

    }

    void Flip()
    {
        isFacingRight = !isFacingRight;

        Vector3 localScale = transform.localScale;
        localScale.x *= -1;

        transform.localScale = localScale;
    }

    IEnumerator Hop()
    {
        while (true)
        {
            if (IsGrounded())
            {
                float hopDirection = playerDetected ? chaseDirection : patrolDirection;

                // Reset previous horizontal momentum
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);

                // Hop in the current patrol direction
                rb.AddForce(new Vector2(horizontalHopForce * hopDirection, hopForce), ForceMode2D.Impulse);
            }

            yield return new WaitForSeconds(hopInterval);
        }
    }

    bool IsGrounded()
    {
        return Physics2D.Raycast(
            transform.position,
            Vector2.down,
            groundCheckDistance,
            groundLayer
        );
    }

    void CheckPatrolDirection()
    {
        // Reached the right patrol boundary
        if (patrolDirection == 1 &&
            transform.position.x >= rightPatrolPoint.position.x - turnBuffer)
        {
            patrolDirection = -1;
        }

        // Reached the left patrol boundary
        else if (patrolDirection == -1 &&
                 transform.position.x <= leftPatrolPoint.position.x + turnBuffer)
        {
            patrolDirection = 1;
        }

        // Make sure the slime faces its movement direction
        if (patrolDirection == 1 && !isFacingRight)
        {
            Flip();
        }
        else if (patrolDirection == -1 && isFacingRight)
        {
            Flip();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerHealth playerHealth = collision.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(1);
            }
        }
    }
}