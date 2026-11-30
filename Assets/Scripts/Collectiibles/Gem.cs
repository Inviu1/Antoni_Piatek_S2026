using UnityEngine;

public class Gem : MonoBehaviour
{
    public int coinValue = 5;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.AddCoin(coinValue);
            }
            Destroy(gameObject);
        }
    }
}
