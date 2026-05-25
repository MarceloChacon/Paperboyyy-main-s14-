using UnityEngine;

public class StaticObstacleSpawner : MonoBehaviour
{
    [Header("Spawn Configuration")]
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] GameObject[] obstaclePrefabs;

    [Header("Probability")]
    [Range(0f, 1f)]
    [SerializeField] float spawnChance = 0.7f;

    void Start()
    {
        SpawnObstacle();
    }

    void SpawnObstacle()
    {
        // Decide si este tramo tendrá obstáculo o no
        if (Random.value > spawnChance)
        {
            return;
        }

        // Verifica que haya puntos y prefabs asignados
        if (spawnPoints.Length == 0 || obstaclePrefabs.Length == 0)
        {
            Debug.LogWarning("No hay puntos de spawn o prefabs asignados.");
            return;
        }

        // Escoge una posición aleatoria
        Transform selectedSpawnPoint =
            spawnPoints[Random.Range(0, spawnPoints.Length)];

        // Escoge un obstáculo aleatorio
        GameObject selectedObstacle =
            obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];

        // Crea el obstáculo como hijo del tramo
        Instantiate(
            selectedObstacle,
            selectedSpawnPoint.position,
            selectedSpawnPoint.rotation,
            transform
        );
    }
}