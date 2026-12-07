using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;

    public float spawnInterval = 1.5f;
    public float spawnY = 6f;
    public float laneDistance = 2f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }

    void SpawnObstacle()
    {
        // Randomly choose left, middle or right
        int randomLane = Random.Range(0, 3);

        // Lane positions: -2, 0, 2
        float spawnX = (randomLane - 1) * laneDistance;

        Vector3 spawnPosition = new Vector3(
            spawnX,
            spawnY,
            0f
        );

        Instantiate(
            obstaclePrefab,
            spawnPosition,
            Quaternion.identity
        );
    }
}
