using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButton : MonoBehaviour
{
    public void Test()
    {
        Debug.Log("TEST WORKS");
    }


    public void BackToMenu()
    {
        Debug.Log("Menu button clicked");
        SceneManager.LoadScene("SampleScene");
        Handheld.Vibrate();
        // change type of vibreate later?, at last look into it man come on, lock in
        // and copy changes to othe button when (if) done
    }

}
