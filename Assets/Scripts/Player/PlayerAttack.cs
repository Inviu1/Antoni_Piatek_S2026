using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    public GameObject attackHitbox; // Reference to the attack hitbox GameObject
    public float attackDuration = 0.2f;
    public float attackCooldown = 0.5f;

    private bool canAttack = true;
    private bool isAttacking = false;
    public InputActionReference attackAction; // Reference to the attack input action
    public PlayerMovement playerMovement; // Reference to the PlayerMovement script

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        if (canAttack && !isAttacking && playerMovement.canAttack)
        {
            StartCoroutine(PerformAttack());
        }
    }

    private IEnumerator PerformAttack()
    {
        isAttacking = true;
        canAttack = false;
        // Activate the attack hitbox
        attackHitbox.SetActive(true);
        // Wait for the attack duration
        yield return new WaitForSeconds(attackDuration);
        // Deactivate the attack hitbox
        attackHitbox.SetActive(false);
        // Wait for the cooldown duration
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
        isAttacking = false;
    }
    private void OnEnable()
    {
        if(attackAction != null)
        {
            attackAction.action.performed += OnAttackPerformed;
        }
    }
    private void OnDisable()
    {
        if(attackAction != null)
        {
            attackAction.action.performed -= OnAttackPerformed;
        }
    }
}
