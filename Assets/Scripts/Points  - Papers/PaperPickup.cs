using UnityEngine;

public class PaperPickup : MonoBehaviour
{
    [SerializeField] Transform visual;
    [SerializeField] float rotateSpeed = 90f;
    [SerializeField] Collider pickupTrigger;

    [Header("Floating Movement")]
    [SerializeField] float floatSpeed = 1.5f;
    [SerializeField] float floatHeight = 0.08f;

    [Header("Pickup Sound")]
    [SerializeField] AudioClip pickupSound;
    [SerializeField] float pickupVolume = 0.5f;

    bool collected = false;
    Vector3 visualStartLocalPosition;

    void Start()
    {
        if (visual != null)
        {
            visualStartLocalPosition = visual.localPosition;
        }
    }

    void Update()
    {
        if (visual != null)
        {
            // Rotates the paper so it catches the player's attention
            visual.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.Self);

            // Makes the paper float softly up and down
            float newY = visualStartLocalPosition.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;

            visual.localPosition = new Vector3(
                visualStartLocalPosition.x,
                newY,
                visualStartLocalPosition.z
            );
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected)
            return;

        Transform playerRoot = other.transform.root;

        if (!playerRoot.CompareTag("Player"))
            return;

        if (PaperManager.Instance == null)
            return;

        bool success = PaperManager.Instance.CollectPaper();

        if (!success)
            return;

        collected = true;

        if (pickupTrigger != null)
            pickupTrigger.enabled = false;

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, pickupVolume);
        }

        Destroy(gameObject);
    }
}