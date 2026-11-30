using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManager : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(gameObject.transform);
    }
    void Update()
    {
        
    }
}
