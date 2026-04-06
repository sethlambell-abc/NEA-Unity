using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class NowPlayingUI : MonoBehaviour
{
    public TextMeshProUGUI nowPlayingText;
    public CanvasGroup canvasGroup;
    public float fadeDuration = 0.5f;
    public float displayTime = 3f;

    void Awake()
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0; // start hidden
    }

    public void ShowNowPlaying(string trackName)
    {
        nowPlayingText.text = $"Now Playing: {trackName}";
        StopAllCoroutines();
        StartCoroutine(ShowPopup());
    }

    private IEnumerator ShowPopup()
    {
        // Fade in
        float time = 0f;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0, 1, time / fadeDuration);
            yield return null;
        }

        yield return new WaitForSeconds(displayTime);

        // Fade out
        time = 0f;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1, 0, time / fadeDuration);
            yield return null;
        }
    }
}