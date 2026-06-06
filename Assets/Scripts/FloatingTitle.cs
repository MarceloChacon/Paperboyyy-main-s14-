using UnityEngine;

public class FloatingTitle : MonoBehaviour
{
    [SerializeField] private float floatSpeed = 1.2f;
    [SerializeField] private float floatHeight = 0.2f;
    [SerializeField] private float rotateSpeed = 10f;

    private Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        float newY = startPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;

        transform.position = new Vector3(
            startPosition.x,
            newY,
            startPosition.z
        );

        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
    }
}