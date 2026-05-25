using System.Collections;
using TMPro;
using UnityEngine;

public class PointsFeedback : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] TMP_Text pointsText;
    [SerializeField] CanvasGroup canvasGroup;

    [Header("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip highPointsSound;
    [SerializeField] AudioClip mediumPointsSound;
    [SerializeField] AudioClip lowPointsSound;

    [Header("Visual Settings")]
    [SerializeField] Color highPointsColor = new Color(0.2f, 1f, 0.35f);
    [SerializeField] Color mediumPointsColor = new Color(1f, 0.8f, 0.1f);
    [SerializeField] Color lowPointsColor = new Color(1f, 0.25f, 0.1f);

    [SerializeField] float highPointsFontSize = 82f;
    [SerializeField] float mediumPointsFontSize = 70f;
    [SerializeField] float lowPointsFontSize = 60f;

    [Header("Animation")]
    [SerializeField] float displayTime = 5f;
    [SerializeField] float riseDistance = 80f;

    private RectTransform rectTransform;
    private Vector2 startPosition;
    private Coroutine feedbackCoroutine;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        startPosition = rectTransform.anchoredPosition;

        canvasGroup.alpha = 0f;
    }

    public void ShowPoints(int points)
    {
        if (feedbackCoroutine != null)
        {
            StopCoroutine(feedbackCoroutine);
        }

        ConfigureFeedback(points);

        feedbackCoroutine = StartCoroutine(AnimateFeedback());
    }

    void ConfigureFeedback(int points)
    {
        pointsText.text = "+" + points;

        if (points >= 100)
        {
            pointsText.color = highPointsColor;
            pointsText.fontSize = highPointsFontSize;
            PlaySound(highPointsSound);
        }
        else if (points >= 50)
        {
            pointsText.color = mediumPointsColor;
            pointsText.fontSize = mediumPointsFontSize;
            PlaySound(mediumPointsSound);
        }
        else
        {
            pointsText.color = lowPointsColor;
            pointsText.fontSize = lowPointsFontSize;
            PlaySound(lowPointsSound);
        }
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    IEnumerator AnimateFeedback()
    {
        float elapsedTime = 0f;

        rectTransform.anchoredPosition = startPosition;
        canvasGroup.alpha = 1f;

        while (elapsedTime < displayTime)
        {
            elapsedTime += Time.unscaledDeltaTime;

            float progress = elapsedTime / displayTime;

            rectTransform.anchoredPosition =
                startPosition + Vector2.up * riseDistance * progress;

            if (progress > 0.65f)
            {
                float fadeProgress = (progress - 0.65f) / 0.35f;
                canvasGroup.alpha = 1f - fadeProgress;
            }

            yield return null;
        }

        canvasGroup.alpha = 0f;
        rectTransform.anchoredPosition = startPosition;
        feedbackCoroutine = null;
    }
}