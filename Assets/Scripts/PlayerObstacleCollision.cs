using UnityEngine;

public class PlayerObstacleCollision : MonoBehaviour
{
    [Header("Feedback")]
    [SerializeField] private CrashFeedback crashFeedback;

    [Header("Arduino")]
    [SerializeField] private ArduinoReader arduinoReader;

    [Header("Game Over")]
    [SerializeField] private GameOverManager gameOverManager;

    [Header("Tags")]
    [SerializeField] private string softObstacleTag = "Obstacle2";
    [SerializeField] private string fatalObstacleTag = "Obstacle1";

    [Header("Lives")]
    [SerializeField] private int maxLives = 3;
    private int currentLives;

    [Header("Obstacle Disappear Effect")]
    [SerializeField] private GameObject disappearEffectPrefab;
    [SerializeField] private float destroyDelay = 0.35f;

    [Header("Damage Cooldown")]
    [SerializeField] private float damageCooldown = 0.6f;
    private bool canTakeDamage = true;

    void Start()
    {
        currentLives = maxLives;
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Collision with: " + collision.gameObject.name + " | Tag: " + collision.gameObject.tag);

        Transform softObstacle = FindTaggedParent(collision.transform, softObstacleTag);
        Transform fatalObstacle = FindTaggedParent(collision.transform, fatalObstacleTag);

        if (softObstacle != null)
        {
            HandleSoftObstacle(softObstacle);
        }
        else if (fatalObstacle != null)
        {
            HandleFatalObstacle(fatalObstacle);
        }
    }

    void HandleSoftObstacle(Transform obstacle)
    {
        if (!canTakeDamage)
            return;

        canTakeDamage = false;
        currentLives--;

        Debug.Log("Choque con obstáculo leve. Vidas restantes: " + currentLives);

        VibrateArduino();

        if (crashFeedback != null)
        {
            crashFeedback.PlayLightCrash();
        }

        DestroyObstacleWithEffect(obstacle);

        if (currentLives <= 0)
        {
            if (gameOverManager != null)
            {
                gameOverManager.TriggerGameOver();
            }
        }
        else
        {
            Invoke(nameof(ResetDamageCooldown), damageCooldown);
        }
    }

    void HandleFatalObstacle(Transform obstacle)
    {
        Debug.Log("Choque con obstáculo fatal.");

        VibrateArduino();

        if (crashFeedback != null)
        {
            crashFeedback.PlayHeavyCrash();
        }

        DestroyObstacleWithEffect(obstacle);

        if (gameOverManager != null)
        {
            gameOverManager.TriggerGameOver();
        }
    }

    void VibrateArduino()
    {
        Debug.Log("Intentando vibrar Arduino...");

        if (arduinoReader != null)
        {
            arduinoReader.VibrateMotor();
        }
        else
        {
            Debug.LogWarning("ArduinoReader no está asignado en PlayerObstacleCollision.");
        }
    }

    void DestroyObstacleWithEffect(Transform obstacle)
    {
        if (obstacle == null)
            return;

        if (disappearEffectPrefab != null)
        {
            Instantiate(
                disappearEffectPrefab,
                obstacle.position,
                obstacle.rotation
            );
        }

        Collider[] colliders = obstacle.GetComponentsInChildren<Collider>();

        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }

        Destroy(obstacle.gameObject, destroyDelay);
    }

    Transform FindTaggedParent(Transform startTransform, string targetTag)
    {
        Transform current = startTransform;

        while (current != null)
        {
            if (current.CompareTag(targetTag))
            {
                return current;
            }

            current = current.parent;
        }

        return null;
    }

    void ResetDamageCooldown()
    {
        canTakeDamage = true;
    }
}