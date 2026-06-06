using UnityEngine;

public class PlayerCrashHandler : MonoBehaviour
{
    [SerializeField] private GameOverManager gameOverManager;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            gameOverManager.TriggerGameOver();
        }
    }
}