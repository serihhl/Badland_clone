using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseScreen : MonoBehaviour
{
    GameManager gm;
    private void Start()
    {
        gm = FindAnyObjectByType<GameManager>();
    }
    public void LoadMenuScene()
    {
        print("xxx");
        SceneManager.LoadScene(0);
    }
    public void Quit()
    {
        Application.Quit();
    }
    public void Continue()
    {
        gm.LoadFromCheckpoint();
    }
}
