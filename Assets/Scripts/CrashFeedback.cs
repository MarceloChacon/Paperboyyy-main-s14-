using System.Collections;
using UnityEngine;

public class CrashFeedback : MonoBehaviour
{
    [Header("Camera")]
    [SerializeField] private FirstPersonCameraEffects cameraEffects;

    [Header("Red Flash")]
    [SerializeField] private CanvasGroup redFlash;
    [SerializeField] private float flashDuration = 0.4f;
    [SerializeField] private float maxAlpha = 0.45f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip lightCrashSound;
    [SerializeField] private AudioClip heavyCrashSound;

    private Coroutine flashCoroutine;

        void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            PlayLightCrash();
        }

        if (Input.GetKeyDown(KeyCode.V))
        {
            PlayHeavyCrash();
        }
    }

    public void PlayLightCrash()
    {
        PlayFeedback(lightCrashSound);
    }

    public void PlayHeavyCrash()
    {
        PlayFeedback(heavyCrashSound);
    }

    void PlayFeedback(AudioClip clip)
    {
        if (cameraEffects != null)
        {
            cameraEffects.PlayCrashShake();
        }

        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }

        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        flashCoroutine = StartCoroutine(RedFlashRoutine());
    }

    IEnumerator RedFlashRoutine()
    {
        if (redFlash == null)
            yield break;

        float elapsed = 0f;

        while (elapsed < flashDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = elapsed / flashDuration;

            if (progress < 0.5f)
            {
                redFlash.alpha = Mathf.Lerp(0f, maxAlpha, progress * 2f);
            }
            else
            {
                redFlash.alpha = Mathf.Lerp(maxAlpha, 0f, (progress - 0.5f) * 2f);
            }

            yield return null;
        }

        redFlash.alpha = 0f;
        flashCoroutine = null;
    }
}
