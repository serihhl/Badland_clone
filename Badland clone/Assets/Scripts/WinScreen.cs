using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreen : MonoBehaviour
{
    private void Awake()
    {
        AudioFW.Play("Win sound");
    }
    public void LoadMenuScene()
    {
        print("xxx");
        SceneManager.LoadScene(0);
    }

    public void LoadNextScene()
    {
        SceneManager.LoadScene(2);  
    }
    public void Quit()
    {
        Application.Quit();
    }
}
