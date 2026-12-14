using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    
    public void LoadScene()
    {
        print("xxx");
        SceneManager.LoadScene(1);
    }
   
    public void Quit()
    {
        Application.Quit();
    }
}
