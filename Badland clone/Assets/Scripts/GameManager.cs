using NUnit.Framework;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Transactions;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    Character character;
    Checkpoint checkpoint;
    [SerializeField] GameObject characterPrefab;
    public List<Character> characters;
    public List<Checkpoint> checkpoints;
    public List<Multiply> multipliers;
    public List<PickUpItemType> charaterItems;
    Transform multiplyPos;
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
            LoadFromCheckpoint();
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
        else if (checkpointToLoad != null)
        {
            checkpointToLoad = transform;
        }
       
        var cha = Instantiate(characterPrefab);
        characters.Add(cha.GetComponent<Character>());
        cha.transform.position = checkpointToLoad.position;
    }
    public void LoadScene(string newScene)
    {
        scene = newScene;
        //checkpointToLoad = null;
        LoadFromCheckpoint();
    }
    public void PickUpActivated(PickUpItemType pickup) {
       if (charaterItems.Contains(pickup)) {
            foreach(Character cha in characters) {
                cha.PickUpActivated(pickup);
            }
        }
       
    }
    public void CheckpointFound(Transform newCheck)
    {
        checkpointToLoad = newCheck;
        checkpoints.Add(checkpointToLoad.GetComponent<Checkpoint>());
        Debug.Log("new checkpoint found");
    }

    public void MultiplierFound(Transform trans)
    {
        multiplyPos = trans;
    }
    public void MultiplyItem()
    {
        var clone = Instantiate(characterPrefab); 
        characters.Add(clone.GetComponent<Character>());
        clone.layer = LayerMask.NameToLayer("player");
        clone.tag = "Player";
        clone.transform.position = multiplyPos.position;

    }
    private void Start() {
        if (scene == "")
        {
            scene = SceneManager.GetActiveScene().name;
            LoadFromCheckpoint();
            mlp = FindAnyObjectByType<Multiply>();
            
        }
    }
}
