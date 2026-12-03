using UnityEngine; using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager current;
    public EnemySpawner enemySpawner;
    public string nextLevel; 
    void Awake() {
        if (current) { Destroy(current.gameObject); }
        current = this;
    }

    void Start() {
        if (GameManager.Singleton.gameState == GameState.TitleScreen) {
            GameManager.Singleton.gameState = GameState.Running;
        }
    }

    public void NextLevel() {
        if (nextLevel=="") return;
        SceneManager.LoadScene(nextLevel, LoadSceneMode.Single);
    }
}
