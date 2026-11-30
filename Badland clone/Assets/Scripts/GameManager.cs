using NUnit.Framework;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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
        SceneManager.LoadScene(scene);
        var cha = Instantiate(characterPrefab);
        cha.transform.position = checkpointToLoad.position;
    }
    public void LoadScene(string newScene)
    {
        scene = newScene;
        var checkpoints = FindObjectsByType<Checkpoint>();
        checkpointToLoad = null;
        foreach (var c in checkpoints)
        {
            if (c.levelStart)
            {
                checkpointToLoad = c.transform;
            }
        }
        if (checkpointToLoad == null)
            Debug.LogError("No starting checkpoint");
        LoadFromCheckpoint();
    }
    public void PickUpActivated(PickUpItemType pickup) {

       if (charaterItems.Contains(pickup)) {
            character.PickUpActivated(pickup);
        }

    }
    public void CheckpointFound(Transform t)
    {
        checkpointToLoad = t;
    }

    private void Start() {

        character = FindAnyObjectByType<character>();
    }

}
