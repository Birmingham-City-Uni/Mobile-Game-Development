using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private bool hasCrashed = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasCrashed)
            return;

        if (other.CompareTag("Obstacle"))
        {
            hasCrashed = true;
            GameManager.Instance.GameOver();
        }
    }
}
