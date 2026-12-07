using UnityEngine;

public class Button : MonoBehaviour
{
    Rigidbody2D rb;
    public Vector2 direction = Vector2.down;

    private void Start() {

        rb = GetComponent<Rigidbody2D>();

    }

    private void OnCollisionEnter2D(Collision2D collision) {

        print("button pressed");
        rb.transform.localPosition = direction;

    }
}
