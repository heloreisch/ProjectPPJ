
using UnityEngine;

public class SpawnGameObjects : MonoBehaviour
{
    [Header("Intervalo de criação")]
    public float secondsBetweenSpawning = 0.1f;

    [Header("Posição dos inimigos")]
    public float xMinRange = -25.0f;
    public float xMaxRange = 25.0f;

    public float yMinRange = 8.0f;
    public float yMaxRange = 25.0f;

    public float zMinRange = -25.0f;
    public float zMaxRange = 25.0f;

    [Header("Inimigos disponíveis")]
    public GameObject[] spawnObjects;

    private float nextSpawnTime;

    void Start()
    {
        nextSpawnTime = Time.time + secondsBetweenSpawning;
    }

    void Update()
    {
        if (ShooterGameManager.gm != null)
        {
            if (ShooterGameManager.gm.gameIsOver)
                return;
        }

        if (Time.time >= nextSpawnTime)
        {
            MakeThingToSpawn();

            nextSpawnTime = Time.time + secondsBetweenSpawning;
        }
    }

    void MakeThingToSpawn()
    {
        if (spawnObjects == null || spawnObjects.Length == 0)
            return;

        Vector3 spawnPosition;

        spawnPosition.x = Random.Range(xMinRange, xMaxRange);
        spawnPosition.y = Random.Range(yMinRange, yMaxRange);
        spawnPosition.z = Random.Range(zMinRange, zMaxRange);

        int objectToSpawn = Random.Range(0, spawnObjects.Length);

        GameObject spawnedObject = Instantiate(
            spawnObjects[objectToSpawn],
            spawnPosition,
            transform.rotation
        );

        spawnedObject.transform.parent = transform;
    }
}
