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
    public float StunTime = 0.2f;
    Character character;
    Checkpoint checkpoint;
    [SerializeField] GameObject characterPrefab;
    [SerializeField] List<Character> characters;
    [Tooltip("Check this if starting GameManager directly from scene")]
    [SerializeField] bool testingFromPlayableScene;
    public List<Multiply> multipliers;
    public List<PickUpItemType> charaterItems;
    Transform multiplyPos;
    Vector2? checkpointToLoad;
    string scene;
    CameraController camera;
    Multiply mlp;
    Teleport tp;
    Character cha;
    public int characterSize { get; private set;  }
    public int characterSpeed { get; private set; }
    public int howMany;
    public GameObject[] characterPrefabs;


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
        //if (Keyboard.current.sKey.wasPressedThisFrame)
        //{
        //    AudioFW.Play("10x multiply");
        //    print("boom");
        //}
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadFromCheckpoint();
        }
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            SceneManager.LoadScene(3);
        }
        //if (Keyboard.current.aKey.wasPressedThisFrame)
        //{
        //    multiplyPos = characters[0].transform;
        //    MultiplyItem();
        //}
        //if (Keyboard.current.mKey.wasPressedThisFrame)
        //{
        //    character.animator.Play("lasered character");
        //}
        var gms = FindObjectsByType<GameManager>();
        howMany = gms.Length;

        for (int i = 0; i < characters.Count; i++)
        {
           if (characters[i].transform.position.x < camera.transform.position.x + camera.deathEdge)
            {
                AudioFW.Play("outside screen");
                characters[i].Death();
                i--;
            }
        }
    }

    public void LoadFromCheckpoint()
    {
        StartCoroutine(LoadCoroutine());
    }
    IEnumerator LoadCoroutine()
    {
        SceneManager.LoadScene(scene);
        AudioFW.Play("BG music");
        AudioFW.Play("bg ambience");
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
        mlp = FindAnyObjectByType<Multiply>();
        camera = FindAnyObjectByType<CameraController>();
        tp = FindAnyObjectByType<Teleport>();
        

        characterSpeed = 0;
        characterSize = 0;

        int selectedIndex = PlayerPrefs.GetInt("SelectedCharacter", 0);
        
            var cha = Instantiate(characterPrefabs[selectedIndex]);
            var chaScript = cha.GetComponent<Character>();
            characters.Add(chaScript);
            chaScript.SizeSpeedValuesChanged();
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
        var existingCha = FindAnyObjectByType<Character>();
        // TODO : specific character


        int selectedIndex = PlayerPrefs.GetInt("SelectedCharacter", 0);
        var clone = Instantiate(characterPrefabs[selectedIndex]);
            characters.Add(clone.GetComponent<Character>());

            if (existingCha != null)
            {
                clone.transform.localScale = existingCha.transform.localScale;
                var rb = clone.GetComponent<Rigidbody2D>();
                rb.linearVelocity = existingCha.GetComponent<Rigidbody2D>().linearVelocity;
            }
            //clone.layer = LayerMask.NameToLayer("player");
            //clone.tag = "Player";

            clone.transform.position = multiplyPos.position;
        }

    
    private void Start()
    {
        if (testingFromPlayableScene)
        {
            testingFromPlayableScene = false;
            scene = SceneManager.GetActiveScene().name;
            LoadFromCheckpoint();
            cha = GetComponent<Character>();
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
                print("found rightmost!!");
            }
        }
        return rightmost;
    }

    //public Vector3? CharacterOverEdge() {
    //    Vector3? chaPos = null;
    //    foreach (var c in characters) {
           
    //            chaPos = c.transform.position;
    //            print("found the one left behind!!");
    //    }
    //    return chaPos;
    //}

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
            AudioFW.Play("Potion pickup");
            characterSize++;
        } else if (pickup == PickUpItemType.SmallerChar) {
            print("Smaller");
            AudioFW.Play("Potion pickup");
            characterSize--;
        } else if (pickup == PickUpItemType.FasterChar) {
            print("Faster");
            AudioFW.Play("acceleration item");
            characterSpeed++;
        } else if (pickup == PickUpItemType.SlowerChar) {
            print("Slower");
            AudioFW.Play("acceleration item");
            characterSpeed--;
        }
        characterSpeed = Mathf.Clamp(characterSpeed, -3, 3);
        characterSize = Mathf.Clamp(characterSize, -3, 3);

        foreach (Character cha in characters) {
            cha.SizeSpeedValuesChanged();
            //camera.CameraSpeedChanged();
            }
    }

    public void StunTimer() {
        foreach (Character cha in characters) {
            cha.SizeSpeedValuesChanged();
            cha.Stunned();
        }
    }

    //public void TeleportationIn() {

    //    print("teleported in");

    //    foreach(Character cha in characters) {
    //        cha.Teleported();
    //    }
    //}
}
