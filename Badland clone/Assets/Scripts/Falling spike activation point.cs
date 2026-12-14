using UnityEngine;

public class FallingSpikeActivationPoint : MonoBehaviour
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
