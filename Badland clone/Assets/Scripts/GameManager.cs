using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public partial class GameManager : MonoBehaviour
{
    [AutoStaticsCleanup]
    public static GameManager instance;
    Character character;
    Checkpoint checkpoint;
    [SerializeField] GameObject characterPrefab;
    [SerializeField] List<Character> characters;
    public List<Multiply> multipliers;
    public List<PickUpItemType> charaterItems;
    Transform multiplyPos;
    Vector2? checkpointToLoad;
    public string scene;
    CameraController camera;
    Multiply mlp;
    Teleport tp;
    Door door;
    public int characterSize { get; private set;  }
    public int characterSpeed { get; private set; }
    public int cameraSpeed { get; private set; }
    public int howMany;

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
    public void CheckpointFound(Vector2 newCheck)
    {
        checkpointToLoad = newCheck;
        Debug.Log("new checkpoint found");
    }

    void Update()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadFromCheckpoint();
        }
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(3);
        }
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            multiplyPos = characters[0].transform;
            MultiplyItem();
        }
        var gms = FindObjectsByType<GameManager>();
        howMany = gms.Length;
    }

    public void LoadFromCheckpoint()
    {
        StartCoroutine(LoadCoroutine());
    }
    IEnumerator LoadCoroutine()
    {
        SceneManager.LoadScene(scene);
        characters.Clear();
        yield return null;

        if (checkpointToLoad == null)
        {
            var checkpoints = FindObjectsByType<Checkpoint>();
            foreach (var c in checkpoints)
            {
                if (c.levelStart)
                {
                    checkpointToLoad = c.transform.position;
                }
            }
            if (checkpointToLoad == null)
                Debug.LogError("No starting checkpoint");
        }
        var cha = Instantiate(characterPrefab);
        characters.Add(cha.GetComponent<Character>());
        cha.transform.position = checkpointToLoad.Value;
    }

    public void LoadScene(string newScene)
    {
        scene = newScene;
        //checkpointToLoad = null;
        LoadFromCheckpoint();
    }

    public void MultiplierFound(Transform newMulti)
    {
        multiplyPos = newMulti;
    }
    public void MultiplyItem()
    {
        
        var clone = Instantiate(characterPrefab);
        characters.Add(clone.GetComponent<Character>());
        //clone.layer = LayerMask.NameToLayer("player");
        //clone.tag = "Player";
        clone.transform.position = multiplyPos.position;

    }
    private void Start()
    {
        if (scene == "")
        {
            scene = SceneManager.GetActiveScene().name;
            LoadFromCheckpoint();
            mlp = FindAnyObjectByType<Multiply>();
            camera = FindAnyObjectByType<CameraController>();
            tp = FindAnyObjectByType<Teleport>();
            door = FindAnyObjectByType<Door>();

        }
    }
    public Vector3? GetrightmostCha()
    {
        Vector3? rightmost = null;
        if (characters.Count == 0)
            print("zero");
        foreach (var c in characters)
        {
            // if rightmost == null OR we found character even more right
            if (!rightmost.HasValue || c.transform.position.x > rightmost.Value.x)
            {
                rightmost = c.transform.position;
            }
        }
        return rightmost;
    }

    public Vector3? CharacterOverEdge() {
        Vector3? chaPos = null;
        foreach (var c in characters) {
            chaPos = c.transform.position;
        }
        return chaPos;
    }

    public void CharacterDied(Character c)
    {

        characters.Remove(c);
        if (characters.Count == 0)
        {
            print("last character died");
            LoadFromCheckpoint();
        }
    }

    public void PickUpActivated(PickUpItemType pickup) {

        if (pickup == PickUpItemType.BiggerChar) {
            print("Bigger");
            characterSize++;
        } else if (pickup == PickUpItemType.SmallerChar) {
            print("Smaller");
            characterSize--;
        } else if (pickup == PickUpItemType.FasterChar) {
            print("Faster character");
            characterSpeed++;
        } else if (pickup == PickUpItemType.SlowerChar) {
            print("Slower character");
            characterSpeed--;
        } else if (pickup == PickUpItemType.FasterCam) {
            print("Faster camera");
            cameraSpeed++;
            camera.CameraSpeedChanged();
        } else if (pickup == PickUpItemType.SlowerCam) {
            print("Slower camera");
            cameraSpeed--;
            camera.CameraSpeedChanged();
        }
        foreach(Character cha in characters) {
                cha.SizeSpeedValuesChanged();
            }
    }

    public void TeleportationIn() {

        print("teleported in");

        foreach(Character cha in characters) {
            cha.Teleported();
        }
    }
}
