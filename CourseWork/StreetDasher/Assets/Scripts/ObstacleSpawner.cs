using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;

    [Header("Spawning")] // Header for the spawning settings in the Inspector
    public float spawnInterval = 1.5f;
    // Minimum time between spawns to prevent obstacles from spawning too quickly
    public float minimumSpawnInterval = 0.7f;
    public float spawnY = 6f;
    public float laneDistance = 2f;
    

    [Header("Difficulty")]
    public float obstacleSpeed = 5f;
    public float maximumObstacleSpeed = 10f;
    public float difficultyIncrease = 0.1f;

    private float timer;

    void Update()
    {
        // Gameplay is frozen during Game Over
        if (Time.timeScale == 0f)
            return;

        timer += Time.deltaTime;

        // Gradually increase difficulty
        spawnInterval = Mathf.Max(
            minimumSpawnInterval,
            spawnInterval - difficultyIncrease * Time.deltaTime
        );

        obstacleSpeed = Mathf.Min(
            maximumObstacleSpeed,
            obstacleSpeed + difficultyIncrease * Time.deltaTime
        );

        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }

    void SpawnObstacle()
    {
        int randomLane = Random.Range(0, 3); // Randomly select one of the three lanes (0, 1, or 2)

        float spawnX = (randomLane - 1) * laneDistance;

        Vector3 spawnPosition = new Vector3(
            spawnX,
            spawnY,
            0f
        );

        GameObject obstacle = Instantiate(
            obstaclePrefab,
            spawnPosition,
            Quaternion.identity
        );

        // Set the speed for each new obstacle
        ObstacleMovement movement =
            obstacle.GetComponent<ObstacleMovement>();

        if (movement != null)
        {
            movement.moveSpeed = obstacleSpeed;
        }
    }
}