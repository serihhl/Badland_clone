using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public string firstLevel;
    
    public void LoadFirstLevel()
    {
        GameManager.instance.LoadScene(firstLevel);
    }
   
    public void Quit()
    {
        Application.Quit();
    }
}
