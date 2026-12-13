using UnityEngine;

public class Fallingpoint : MonoBehaviour
{

    Fallingspike spike;

    private void Start() {

        spike = FindAnyObjectByType<Fallingspike>();

    }

    void OnTriggerEnter2D(Collider2D collision) {

        if (collision.CompareTag("Player")) {
            spike.SpikeActivated();
        }
    }
}
