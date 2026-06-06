using UnityEngine;

public class FootIKFollower : MonoBehaviour
{
    [Header("Left Foot")]
    [SerializeField] private Transform leftFootControl;
    [SerializeField] private Transform leftFootTarget;

    [Header("Right Foot")]
    [SerializeField] private Transform rightFootControl;
    [SerializeField] private Transform rightFootTarget;

    [Header("Settings")]
    [SerializeField] private bool copyRotation = true;
    [SerializeField] private float followSmoothness = 20f;

    void LateUpdate()
    {
        FollowTarget(leftFootControl, leftFootTarget);
        FollowTarget(rightFootControl, rightFootTarget);
    }

    void FollowTarget(Transform control, Transform target)
    {
        if (control == null || target == null)
            return;

        control.position = Vector3.Lerp(
            control.position,
            target.position,
            Time.deltaTime * followSmoothness
        );

        if (copyRotation)
        {
            control.rotation = Quaternion.Lerp(
                control.rotation,
                target.rotation,
                Time.deltaTime * followSmoothness
            );
        }
    }
}