using UnityEngine;

public class Button : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] GameObject door;
    GameManager gm;
    
    public Vector2 direction = Vector2.down;

    private void Start() {

        rb = GetComponent<Rigidbody2D>();
        gm = GameManager.instance;

    }

    private void OnCollisionEnter2D(Collision2D collision) {

        print("button pressed");
        AudioFW.Play("Button");
        door.GetComponent<Door>().Open();
        rb.transform.localPosition = direction;

    }
}
