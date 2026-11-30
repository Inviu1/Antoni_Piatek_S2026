using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    public float MovementSpeed = 5f;
    public Rigidbody2D rb;
    float horizontalMovement;

    public float jumpForce = 5f;
    public float fallMultiplier = 2.5f;
    public float normalGravity = 1f;
    public float jumpCutMultiplier = 0.5f;
    private bool jumpHeld;
    public bool doubleJumpUnlocked = false;
    private int jumpsRemaining = 1;
    public bool wallJumpUnlocked = false;

    public InputActionReference jumpAction;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    public Transform wallCheck;
    public float wallCheckDistance = 0.2f;
    public LayerMask wallLayer;
    private bool isTouchingWall;

    public UnlockNotificationUI notification;
    public int coinCount = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D> (); 
    }
    

    // Update is called once per frame
    void Update()
    {
        isTouchingWall = IsTouchingWall();
        rb.linearVelocity = new Vector2(horizontalMovement * MovementSpeed, rb.linearVelocity.y);

        if(rb.linearVelocity.y < 0)
        {
            rb.gravityScale = normalGravity * fallMultiplier;
        }
        else
        {
            rb.gravityScale = normalGravity;
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;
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
        }
    }
    public bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }
    public void AddCoin(int amount)
    {
        coinCount += amount;

        if (coinCount >= 25 && !doubleJumpUnlocked)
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

    }

    public bool IsTouchingWall()
    {
        return Physics2D.Raycast(wallCheck.position, Vector2.right * transform.localScale.x, wallCheckDistance, wallLayer);
    }
}
