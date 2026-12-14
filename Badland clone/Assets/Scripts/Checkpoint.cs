using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    GameManager gameManager;
    public bool levelStart;
    private void Start()
    {
        gameManager = GameManager.instance;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameManager.CheckpointFound(transform.position);
            AudioFW.Play("checkpoint sound");
            Debug.Log("player hit checkpoint");
        }
    }
}
