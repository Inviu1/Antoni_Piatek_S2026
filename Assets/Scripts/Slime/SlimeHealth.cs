using UnityEngine;

public class SlimeHealth : MonoBehaviour
{
    [Header("Health")]
    public int currentHealth;
    public int MaxHealth = 2;

    [Header("Key Settings")]
    public GameObject keyVisual;
    public bool dropsKey = false;
    public GameObject keyPrefab;

    void Awake()
    {
        currentHealth = MaxHealth;

        // Hide the key when the slime is initialized.
        if (keyVisual != null)
        {
            keyVisual.SetActive(false);
        }
        else
        {
            Debug.LogError("SlimeHealth: KeyVisual is missing on " + gameObject.name);
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        // Drop the actual key if this slime is the key carrier.
        if (dropsKey && keyPrefab != null)
        {
            Instantiate(keyPrefab, transform.position, Quaternion.identity);
        }

        gameObject.SetActive(false);
    }
}
