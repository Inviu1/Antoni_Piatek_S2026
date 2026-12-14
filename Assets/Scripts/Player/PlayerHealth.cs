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
    public Image Emptybeer1;
    public Image Emptybeer2;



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
        Beer1.gameObject.SetActive(currentHealth >= 1);
        Emptybeer1.gameObject.SetActive(currentHealth < 1);

        Beer2.gameObject.SetActive(currentHealth >= 2);
        Emptybeer2.gameObject.SetActive(currentHealth < 2);
    }
}
