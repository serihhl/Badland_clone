using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPassed : MonoBehaviour
{
    public float winTimer = 0f;
    
    void LoadWinScene()
    {
        SceneManager.LoadScene(4);
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Invoke("LoadWinScene", winTimer);
    }
}

