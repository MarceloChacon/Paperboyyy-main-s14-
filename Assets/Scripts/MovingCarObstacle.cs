using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class MovingCarObstacle : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float speed = 8f;

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        rb.useGravity = false;
        rb.isKinematic = true;
    }

    void FixedUpdate()
    {
        Vector3 movement = transform.forward * speed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);
    }
}