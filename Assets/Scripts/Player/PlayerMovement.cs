using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{

    [Header("Movement Settings")]
    public float MovementSpeed = 5f;
    public Rigidbody2D rb;
    float horizontalMovement;
    private bool isFacingRight = true;

    [Header("Jump Settings")]
    [SerializeField]private float jumpForce = 5f;
    public float fallMultiplier = 2.5f;
    public float normalGravity = 1f;
    public float jumpCutMultiplier = 0.5f;
    private bool jumpHeld;
    [SerializeField] private int jumpsRemaining = 1;
    public InputActionReference jumpAction;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("Wall Jump Settings")]
    public Transform wallCheck;
    public float wallCheckDistance = 0.2f;
    public LayerMask wallLayer;
    private bool isTouchingWall;

    [Header("Unlocks")]
    public UnlockNotificationUI notification;
    public int coinCount = 0;
    public bool doubleJumpUnlocked = false;
    public bool wallJumpUnlocked = false;
    public bool canAttack = false;
    public bool dashUnlocked = false;
    public bool hasKey = false;

    [Header("Dash Settings")]
    public float dashSpeed = 15f;
    public float dashDuration = 0.2f;
    private bool isDashing = false;
    public InputActionReference dashAction;
    public float dashCooldown = 2f;
    private bool canDash = true;
    private float originalGravity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D> ();
        originalGravity = rb.gravityScale;
    }
    

    // Update is called once per frame
    void Update()
    {
        isTouchingWall = IsTouchingWall();

        if (!isDashing)
        {
            rb.linearVelocity = new Vector2(horizontalMovement * MovementSpeed, rb.linearVelocity.y);
        }

        if(rb.linearVelocity.y < 0 && !isDashing)
        {
            rb.gravityScale = normalGravity * fallMultiplier;
        }
        else if (!isDashing)
        {
            rb.gravityScale = normalGravity;
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;

        if (horizontalMovement < 0 && isFacingRight)
        {
            Flip();
        }
        else if (horizontalMovement > 0 && !isFacingRight)
        {
            Flip();
        }
    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
    }
    public void Jump(InputAction.CallbackContext context)
    {
        if(IsGrounded())
        {
            jumpsRemaining = doubleJumpUnlocked ? 2 : 1;
        }

        if (context.performed && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpHeld = true;
            jumpsRemaining--;
        }
        else if (context.canceled)
        {
            jumpHeld = false;
            if (rb.linearVelocity.y > 0)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
            }
        }

        if(wallJumpUnlocked && IsTouchingWall() && !IsGrounded() && context.performed)
        {
            rb.linearVelocity = new Vector2(-Mathf.Sign(transform.localScale.x) * jumpForce, jumpForce);
            jumpHeld = true;
            jumpsRemaining = 1;
        }
    }
    public bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
    public void AddCoin(int amount)
    {
        coinCount += amount;

        if (coinCount >= 75 && !doubleJumpUnlocked)
        {
            notification.ShowNotification("Double Jump Unlocked!");
            doubleJumpUnlocked = true;
            jumpsRemaining = 2;


        }
        
        if (coinCount >= 50 && !wallJumpUnlocked)
        {
            notification.ShowNotification("Wall Jump Unlocked!");
            wallJumpUnlocked = true;
        }

        if (coinCount >= 25 && !dashUnlocked)
        {
            notification.ShowNotification("Dash Unlocked!");
            dashUnlocked = true;
        }
        if (coinCount >= 100 && !canAttack)
        {
            notification.ShowNotification("Attack Unlocked!");
            canAttack = true;
        }

    }

    public bool IsTouchingWall() //Bool = if/else
    {
        return Physics2D.Raycast(wallCheck.position, Vector2.right * transform.localScale.x, wallCheckDistance, wallLayer);
    }

    private IEnumerator Dash() //IEnumerator allows to make the code able to pause and resume the exectution using the yield return statement. Pretty cool. (I need System.Collections for that)
    {
        isDashing = true;
        canDash = false;
        rb.gravityScale = 0f;
        float dashDirection = isFacingRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(dashDirection * dashSpeed, 0f);
        yield return new WaitForSeconds(dashDuration);
        isDashing = false;
        rb.gravityScale = originalGravity;

        yield return new WaitForSeconds(dashCooldown);
        
        canDash = true;
    }

    public void Dash(InputAction.CallbackContext context)
    {
        if (context.performed && dashUnlocked && canDash)
        {
            StartCoroutine(Dash()); // StartCoroutine is a method that allows to start a coroutine. Coroutine is a function that can pause its execution and return control to Unity but then continue where it left off on the following frame.

        }
    }
}
