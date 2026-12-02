using NUnit.Framework;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    character character;
    [SerializeField] GameObject characterPrefab;
    [SerializeField] List<character> characters;
    public List<Checkpoint> checkpoints;
    public List<PickUpItemType> charaterItems;
    Transform checkpointToLoad;
    public string scene;
    Multiply mlp;
    private void Awake()
    {
        if (instance == null)
        {
            DontDestroyOnLoad(gameObject);
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Update()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {

        }
    }
    void LoadFromCheckpoint()
    {
        StartCoroutine(LoadCoroutine());
    }
    IEnumerator LoadCoroutine()
    {
        SceneManager.LoadScene(scene);

        yield return null;

        if (checkpointToLoad == null)
        {
            var checkpoints = FindObjectsByType<Checkpoint>();
            foreach (var c in checkpoints)
            {
                if (c.levelStart)
                {
                    checkpointToLoad = c.transform;
                }
            }
            if (checkpointToLoad == null)
                Debug.LogError("No starting checkpoint");
        }
        var cha = Instantiate(characterPrefab);
        cha.transform.position = checkpointToLoad.position;
    }
    public void LoadScene(string newScene)
    {
        scene = newScene;
        checkpointToLoad = null;
        LoadFromCheckpoint();
    }
    public void PickUpActivated(PickUpItemType pickup) {

       if (charaterItems.Contains(pickup)) {
            character.PickUpActivated(pickup);
        }
       //else if (character == null)
        //{

        //}

    }
    public void CheckpointFound(Transform t)
    {
        checkpointToLoad = t;
    }

    private void Start() {
        if (scene == "")
        {
            scene = SceneManager.GetActiveScene().name;
            LoadFromCheckpoint();
        }

    }

}
