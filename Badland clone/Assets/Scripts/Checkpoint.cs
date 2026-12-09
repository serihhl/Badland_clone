using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    GameManager gameManager;
    public bool levelStart;
    private void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameManager.CheckpointFound(transform.position);
            Debug.Log("player hit checkpoint");
        }
    }
}
