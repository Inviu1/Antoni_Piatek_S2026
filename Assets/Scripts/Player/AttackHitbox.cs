using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int damage = 1; // Amount of damage the attack deals

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent<SlimeHealth>(out SlimeHealth slimeHealth))
        {
            slimeHealth.TakeDamage(damage);
        }
    }
}
