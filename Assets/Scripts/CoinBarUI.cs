using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CoinBarUI : MonoBehaviour
{
    public Image Fill;
    public PlayerMovement player;
    public TMP_Text coinText;
    private float currentFill = 0f;
    public float fillSpeed = 3f;
    private float targetFill = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        targetFill = (float)player.coinCount / 100f;
        currentFill = Mathf.MoveTowards(currentFill, targetFill, fillSpeed * Time.deltaTime);
        Fill.fillAmount = currentFill;
        coinText.text = player.coinCount.ToString() + " / 100";
    }
}
