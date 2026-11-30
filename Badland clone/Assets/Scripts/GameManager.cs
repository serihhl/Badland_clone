using NUnit.Framework;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    character character;
    [SerializeField] GameObject characterPrefab;
    [SerializeField] List<character> characters;
    public List<Checkpoint> checkpoints;
    public List<PickUpItemType> charaterItems;
    Transform checkpointToLoad;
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

    public void PickUpActivated(PickUpItemType pickup) {

       if (charaterItems.Contains(pickup)) {
            character.PickUpActivated(pickup);
        }

    }
    public void CheckpointFound()
    {
        
    }

    private void Start() {

        character = FindAnyObjectByType<character>();
    }

}
