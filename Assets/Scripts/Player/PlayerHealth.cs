using UnityEngine;
using UnityEngine.UI;


public class PlayerHealth : MonoBehaviour
{
    public int currentHealth;
    public int MaxHealth = 2;
    public float damageCooldown = 1f;
    private float lastDamageTime = -1f;
    public UnlockNotificationUI notification;
    public Rigidbody2D player;
    public Image Beer1;
    public Image Beer2;
    public Sprite fullBeer;
    public Sprite emptyBeer;


    void Start()
    {
        currentHealth = MaxHealth;
        UpdateHealthUI();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public void TakeDamage(int damage)
    {
        if (Time.time - lastDamageTime < damageCooldown)
        {
            return; // Ignore damage if within cooldown period
        }

        lastDamageTime = Time.time;
        currentHealth -= damage;
        if(currentHealth <= 0)
        {
            Die();
        }
        UpdateHealthUI();
    }
    
    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > MaxHealth)
        {
            currentHealth = MaxHealth;
        }
        UpdateHealthUI();

    }

    public void Die()
    {
        player.gameObject.SetActive(false);
        notification.ShowNotification("You Died! Press R to Restart");
    }
    public void UpdateHealthUI()
    {
        if (currentHealth == 2)
        {
            Beer1.sprite = fullBeer;
            Beer2.sprite = fullBeer;

        }
        else if (currentHealth == 1)
        {
            Beer1.sprite = fullBeer;
            Beer2.sprite = emptyBeer;
        }
        else if (currentHealth == 0)
        {
            Beer1.sprite = emptyBeer;
            Beer2.sprite = emptyBeer;
        }
    }
}
