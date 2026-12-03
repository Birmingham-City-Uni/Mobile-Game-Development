using UnityEngine; using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager current;
    public string nextLevel; 
    void Awake() {
        if (current) { Destroy(current.gameObject); }
        current = this;
    }

    public void NextLevel() {
        SceneManager.LoadScene(nextLevel, LoadSceneMode.Single);
    }
}
