using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float destroyY = -6f;

    void Update()
    {
        // Move the obstacle down the screen
        transform.Translate(
            Vector3.down * moveSpeed * Time.deltaTime,
            Space.World
        );

        // Remove the obstacle after leaving the screen
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }
}