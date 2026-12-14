using UnityEngine;

public class DoorController : MonoBehaviour
{
    public Collider2D solidCollider; // The solid collider that blocks the player

    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement playerMovement = other.GetComponent<PlayerMovement>();
            if (playerMovement != null && playerMovement.hasKey)
            {
                playerMovement.hasKey = false;
                solidCollider.enabled = false;
            }
        }
    }
}
