using UnityEngine;

public class WIn : MonoBehaviour
{
    public UnlockNotificationUI notification;
    public Rigidbody2D player;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            notification.ShowNotification("You Win!");
            player.gameObject.SetActive(false);
        }
    }
}
