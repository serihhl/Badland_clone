using UnityEngine;

public class Button : MonoBehaviour
{
    Rigidbody2D rb;
    Door door;
    GameManager gm;
    
    public Vector2 direction = Vector2.down;

    private void Start() {

        rb = GetComponent<Rigidbody2D>();
        door = FindAnyObjectByType<Door>();
        gm = FindAnyObjectByType<GameManager>();

    }

    private void OnCollisionEnter2D(Collision2D collision) {

        print("button pressed");
        rb.transform.localPosition = direction;
        door.Open();

    }
}
