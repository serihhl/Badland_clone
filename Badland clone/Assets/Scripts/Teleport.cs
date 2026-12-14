using UnityEngine;

public class Teleport : MonoBehaviour {
    public bool start;
    public bool end;
    GameManager gm;
    Rigidbody2D rb;

    private void Start() {

        gm = FindAnyObjectByType<GameManager>();
        rb = FindAnyObjectByType<Rigidbody2D>();

    }

    private void OnCollisionEnter2D(Collision2D collision) {

        if (start == true) {
            //gm.TeleportationIn();
        }
    }

}
