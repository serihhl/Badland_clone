using System;
using UnityEngine;

public class FallingSpikeActivationPoint : MonoBehaviour
{

    [SerializeField] GameObject spike;

    private void Start() {
    }

    void OnTriggerEnter2D(Collider2D collision) {

        if (collision.CompareTag("Player")) {
            //spike.SpikeActivated();
        }
    }
}
