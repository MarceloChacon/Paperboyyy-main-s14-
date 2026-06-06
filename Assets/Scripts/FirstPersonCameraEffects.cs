using System;
using System.Reflection;
using System.Collections;
using UnityEngine;
using Unity.Cinemachine;

public class FirstPersonCameraEffects : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MonoBehaviour steeringSource;
    [SerializeField] private CinemachineCamera cinemachineCamera;

    [Header("Shake Target")]
    [SerializeField] private Transform shakeTarget;

    [Header("Turn Input")]
    [SerializeField] private string inputName = "horizontalInput";

    [Header("Turn Tilt")]
    [SerializeField] private float maxTilt = 4f;
    [SerializeField] private float tiltSmoothness = 5f;

    [Header("Crash Shake")]
    [SerializeField] private float shakeDuration = 0.35f;
    [SerializeField] private float shakeIntensity = 0.12f;

    private float currentTilt = 0f;
    private Vector3 originalShakeTargetLocalPosition;
    private Coroutine shakeCoroutine;

    void Start()
    {
        if (shakeTarget != null)
        {
            originalShakeTargetLocalPosition = shakeTarget.localPosition;
        }
    }

    void Update()
    {
        if (cinemachineCamera == null)
            return;

        HandleTurnTilt();
    }

    void HandleTurnTilt()
    {
        float steeringInput = GetSteeringInput();

        float targetTilt = -steeringInput * maxTilt;

        currentTilt = Mathf.Lerp(
            currentTilt,
            targetTilt,
            Time.deltaTime * tiltSmoothness
        );

        LensSettings lens = cinemachineCamera.Lens;
        lens.Dutch = currentTilt;
        cinemachineCamera.Lens = lens;
    }

    public void PlayCrashShake()
    {
        if (shakeTarget == null)
        {
            Debug.LogWarning("No hay Shake Target asignado en FirstPersonCameraEffects.");
            return;
        }

        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            shakeTarget.localPosition = originalShakeTargetLocalPosition;
        }

        shakeCoroutine = StartCoroutine(CrashShakeRoutine());
    }

    IEnumerator CrashShakeRoutine()
    {
        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            Vector3 randomOffset = new Vector3(
                UnityEngine.Random.Range(-shakeIntensity, shakeIntensity),
                UnityEngine.Random.Range(-shakeIntensity, shakeIntensity),
                0f
            );

            shakeTarget.localPosition = originalShakeTargetLocalPosition + randomOffset;

            yield return null;
        }

        shakeTarget.localPosition = originalShakeTargetLocalPosition;
        shakeCoroutine = null;
    }

    float GetSteeringInput()
    {
        if (steeringSource == null)
        {
            return Input.GetAxisRaw("Horizontal");
        }

        Type type = steeringSource.GetType();

        PropertyInfo property = type.GetProperty(inputName);
        if (property != null)
        {
            object value = property.GetValue(steeringSource);
            return Convert.ToSingle(value);
        }

        FieldInfo field = type.GetField(inputName);
        if (field != null)
        {
            object value = field.GetValue(steeringSource);
            return Convert.ToSingle(value);
        }

        return 0f;
    }
}