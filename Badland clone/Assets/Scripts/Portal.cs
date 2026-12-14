using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] float pullForce = 15f;
    float ogGravityScale;
    Character character;
    Rigidbody2D playerRB;
    LevelPassed lps;
    GameManager gm;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        playerRB = other.attachedRigidbody;
        if (playerRB == null) return;

        ogGravityScale = playerRB.gravityScale;
        playerRB.gravityScale = 0;

        AudioFW.Play("Portal sound");
    }
    private void FixedUpdate()
    {
        if (playerRB == null) return;
        Vector2 direction = ((Vector2)transform.position - playerRB.position).normalized;
        playerRB.AddForce(direction * pullForce, ForceMode2D.Force);

    }

}