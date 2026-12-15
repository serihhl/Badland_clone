using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public string firstLevel;
    private void Awake()
    {
        //AudioFW.Play("Menu music");
    }
    public void LoadFirstLevel()
    {
        GameManager.instance.LoadScene(firstLevel);
    }
   
    public void Quit()
    {
        Application.Quit();
    }
    //public void  SelectCharacter(int characterIndex)
    //{
    //    PlayerPrefs.SetInt("SelectedCharacter", characterIndex);
    //    PlayerPrefs.Save();
    //}
}
