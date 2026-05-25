using UnityEngine;

public class MovingCarSpawner : MonoBehaviour
{
    [Header("Spawn Configuration")]
    [SerializeField] Transform[] spawnPoints;
    [SerializeField] GameObject[] carPrefabs;

    [Header("Probability")]
    [Range(0f, 1f)]
    [SerializeField] float spawnChance = 0.5f;

    void Start()
    {
        SpawnCar();
    }

    void SpawnCar()
    {
        // Decide si este tramo tendrá carro
        if (Random.value > spawnChance)
        {
            return;
        }

        // Verifica que todo esté asignado
        if (spawnPoints.Length == 0 || carPrefabs.Length == 0)
        {
            Debug.LogWarning("No hay puntos de spawn o prefabs de carro asignados.");
            return;
        }

        // Elige aleatoriamente dónde aparecerá el carro
        Transform selectedSpawnPoint =
            spawnPoints[Random.Range(0, spawnPoints.Length)];

        // Elige el modelo de carro
        GameObject selectedCar =
            carPrefabs[Random.Range(0, carPrefabs.Length)];

        // Genera el carro en el punto elegido y como hijo del tramo
        GameObject spawnedCar = Instantiate(selectedCar, selectedSpawnPoint);

        spawnedCar.transform.localPosition = Vector3.zero;
        spawnedCar.transform.localRotation = Quaternion.identity;

        Debug.Log("Carro generado en: " + selectedSpawnPoint.name);
        }
}