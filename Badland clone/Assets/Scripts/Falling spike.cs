using NUnit.Framework;
using System;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;

public class Fallingspike : MonoBehaviour
{

    Rigidbody2D rb;

    private void Start() {

        rb = FindAnyObjectByType<Rigidbody2D>();

    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.CompareTag("Falling")) {

            rb.bodyType = RigidbodyType2D.Kinematic;
            gameObject.transform.SetParent(collision.gameObject.transform);
        }
    }

    public void SpikeActivated() {
        rb.bodyType = RigidbodyType2D.Dynamic;
    }

}
