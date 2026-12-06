using UnityEngine;
using TMPro;
using System.Collections;

public class UnlockNotificationUI : MonoBehaviour
{

    public TMP_Text unlockText;
    public CanvasGroup canvasGroup;
    public float visibleDuration = 2f;
    public float fadeDuration = 1f;
    private Coroutine fadeCoroutine;

    void Start()
    {
        canvasGroup.alpha = 0f;
    }

    public void ShowNotification(string message)
    {
        unlockText.text = message;

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        canvasGroup.alpha = 1f;
        fadeCoroutine = StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        yield return new WaitForSeconds(visibleDuration);
        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            yield return null;
        }
        canvasGroup.alpha = 0f;
        fadeCoroutine = null;
    } 
    }
