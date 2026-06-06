using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuIntroController : MonoBehaviour
{
    [Header("Cyclist")]
    [SerializeField] private Transform cyclistRoot;
    [SerializeField] private Animator cyclistAnimator;

    [Header("Movement Points")]
    [SerializeField] private Transform stopPoint;
    [SerializeField] private Transform exitPoint;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float stopDistance = 0.05f;
    [SerializeField] private float maxMoveTime = 8f;

    [Header("Camera Timing")]
    [SerializeField] private float sideCameraDelay = 3f;
    [SerializeField] private float cameraBlendWait = 1.5f;
    [SerializeField] private float firstPersonHoldTime = 1.2f;

    [Header("Cameras")]
    [SerializeField] private GameObject thirdPersonCamera;
    [SerializeField] private GameObject sideCamera;
    [SerializeField] private GameObject firstPersonCamera;

    [Header("Camera Targets")]
    [SerializeField] private Transform firstPersonCameraTarget;

    [Header("Menu Visuals")]
    [SerializeField] private GameObject menuVisuals;

    [Header("Fade Transition")]
    [SerializeField] private CanvasGroup fadeCanvasGroup;
    [SerializeField] private float fadeDuration = 1f;

    [Header("Scene")]
    [SerializeField] private string gameSceneName = "GameScene";

    private bool introFinished = false;
    private bool playSequenceStarted = false;

    private float lockedX;
    private float lockedY;

    void Start()
    {
        if (cyclistRoot != null)
        {
            lockedX = cyclistRoot.position.x;
            lockedY = cyclistRoot.position.y;
        }

        if (menuVisuals != null)
        {
            menuVisuals.SetActive(false);
        }

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.gameObject.SetActive(true);
        }

        ActivateCamera(thirdPersonCamera);

        if (cyclistAnimator != null)
        {
            cyclistAnimator.speed = 1f;
        }

        StartCoroutine(IntroSequence());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            PressPlay();
        }
    }

    IEnumerator IntroSequence()
    {
        StartCoroutine(SwitchToSideCameraAfterDelay());

        yield return MoveCyclistToZ(stopPoint);

        introFinished = true;

        if (cyclistAnimator != null)
        {
            cyclistAnimator.speed = 0f;
        }

        if (menuVisuals != null)
        {
            menuVisuals.SetActive(true);
        }
    }

    IEnumerator SwitchToSideCameraAfterDelay()
    {
        yield return new WaitForSeconds(sideCameraDelay);

        if (!introFinished)
        {
            ActivateCamera(sideCamera);
        }
    }

    public void PressPlay()
    {
        if (!introFinished)
            return;

        if (playSequenceStarted)
            return;

        playSequenceStarted = true;

        StartCoroutine(PlaySequence());
    }

    IEnumerator PlaySequence()
    {
        if (menuVisuals != null)
        {
            menuVisuals.SetActive(false);
        }

        if (cyclistAnimator != null)
        {
            cyclistAnimator.speed = 1f;
        }

        ActivateCamera(thirdPersonCamera);

        yield return new WaitForSeconds(cameraBlendWait);

        yield return MoveCyclistToZ(exitPoint);

        SnapFirstPersonCameraToTarget();

        ActivateCamera(firstPersonCamera);

        yield return new WaitForSeconds(firstPersonHoldTime);

        yield return FadeOut();

        SceneManager.LoadScene(gameSceneName);
    }

    IEnumerator MoveCyclistToZ(Transform target)
    {
        if (cyclistRoot == null || target == null)
        {
            yield break;
        }

        float elapsedTime = 0f;

        while (Mathf.Abs(cyclistRoot.position.z - target.position.z) > stopDistance)
        {
            elapsedTime += Time.deltaTime;

            if (elapsedTime > maxMoveTime)
            {
                Debug.LogWarning("El ciclista tardó demasiado en llegar al punto. Revisa StopPoint/ExitPoint.");
                break;
            }

            float directionZ = Mathf.Sign(target.position.z - cyclistRoot.position.z);

            Vector3 currentPosition = cyclistRoot.position;

            currentPosition.x = lockedX;
            currentPosition.y = lockedY;
            currentPosition.z += directionZ * moveSpeed * Time.deltaTime;

            cyclistRoot.position = currentPosition;

            if (directionZ != 0)
            {
                Vector3 lookDirection = new Vector3(0f, 0f, directionZ);
                Quaternion targetRotation = Quaternion.LookRotation(lookDirection);

                cyclistRoot.rotation = Quaternion.Slerp(
                    cyclistRoot.rotation,
                    targetRotation,
                    Time.deltaTime * 5f
                );
            }

            yield return null;
        }

        cyclistRoot.position = new Vector3(
            lockedX,
            lockedY,
            target.position.z
        );
    }

    void SnapFirstPersonCameraToTarget()
    {
        if (firstPersonCamera == null || firstPersonCameraTarget == null)
        {
            Debug.LogWarning("FirstPersonCamera o FirstPersonCameraTarget no están asignados.");
            return;
        }

        firstPersonCamera.transform.position = firstPersonCameraTarget.position;
        firstPersonCamera.transform.rotation = firstPersonCameraTarget.rotation;
    }

    IEnumerator FadeOut()
    {
        if (fadeCanvasGroup == null)
        {
            yield break;
        }

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(0f, 1f, timer / fadeDuration);
            yield return null;
        }

        fadeCanvasGroup.alpha = 1f;
    }

    void ActivateCamera(GameObject cameraToActivate)
    {
        if (thirdPersonCamera != null)
            thirdPersonCamera.SetActive(false);

        if (sideCamera != null)
            sideCamera.SetActive(false);

        if (firstPersonCamera != null)
            firstPersonCamera.SetActive(false);

        if (cameraToActivate != null)
            cameraToActivate.SetActive(true);
    }
}